using System.Text.Json;
using Google.GenAI;
using Google.GenAI.Types;
using HostingSystem.Core.Enums;
using HostingSystem.Core.Resources;
using HostingSystem.Core.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace HostingSystem.Service.Services;

public class AiSearchService : IAiSearchService
{
    private readonly ILogger<AiSearchService> _logger;
    private readonly string _apiKey;
    private readonly string _modelId;
    private readonly IHostingListingService _listingService;

    private static Content BuildSystemInstruction() => new()
    {
        Parts = new List<Part>
        {
            new() { Text =
                "הינך עוזר חיפוש בפלטפורמת אירוח לקהל שומר תורה ומצוות. " +
                $"התאריך של היום הוא {TodayInIsrael():yyyy-MM-dd}. " +
                "כאשר מגיעה בקשת חיפוש, יש לקרוא לכלי search_listings עם כל המידע שניתן לחלץ. " +
                "אם חסר מידע עבור שדה מסוים — יש להשמיט את אותו שדה לחלוטין מה-JSON, אל תכלול ערכי null. " +
                "התשובה הסופית: משפט אחד עד שניים בלבד, טקסט רגיל ללא Markdown (ללא כוכביות, מקפים, כותרות). כל משפט מסתיים בנקודה ומשפט שני מתחיל בלי ו׳ החיבור. " +
                "אין לפרט את המודעות בתשובה — הן יוצגו בנפרד על ידי הממשק. " +
                "יש להשתמש בניסוח ניטרלי מגדרית: 'נמצאו', 'לא נמצאו', 'מומלץ לנסות', 'ניתן להרחיב' — ולא בפניה ישירה בגוף שני. " +
                "כאשר ה-FunctionResponse מכיל count גדול מ-0, חובה לציין 'נמצאו [count] מקומות' — אסור לאמר 'לא נמצאו' כשיש תוצאות. " +
                "כאשר count שווה ל-0, יש לציין 'לא נמצאו' ולהציע להרחיב את הבקשה (לדוגמה: הגדלת רדיוס, שינוי תאריך, הסרת מגבלות). " +
                "מיקום: המערכת מחפשת לפי עיר בלבד, לא לפי שכונה או רחוב. " +
                "אם המשתמש ציין שכונה (כגון רמות, גילה, רמת אשכול) — חלץ את שם העיר שלה לשדה city, " +
                "וציין בתשובה הסופית שהתוצאות כוללות את כל העיר ולא רק את השכונה. " +
                "קהל יעד: שלח guestType רק אם המשתמש ציין במפורש 'לגברים', 'לנשים' או 'למשפחה'. " +
                "המילה 'זוג' מציינת NumOfGuests=2 בלבד — אל תשלח guestType עבורה." }
        }
    };

    private static readonly Tool SearchListingsTool = new()
    {
        FunctionDeclarations = new List<FunctionDeclaration>
        {
            new FunctionDeclaration
            {
                Name = "search_listings",
                Description = "מקבל פרמטרי חיפוש ומחזיר מודעות אירוח תואמות",
                Parameters = new Schema
                {
                    Type = "object",
                    Properties = new Dictionary<string, Schema>
                    {
                        ["city"]         = new() { Type = "string",  Description = "שם העיר בעברית (לדוגמה: ירושלים, בני ברק)" },
                        ["date"]         = new() { Type = "string",  Description = "תאריך האירוח בפורמט YYYY-MM-DD" },
                        ["NumOfGuests"]  = new() { Type = "integer", Description = "מספר האורחים הנדרש (מספר שלם חיובי)" },
                        ["type"]         = new() { Type = "integer", Description = "סוג המודעה: 1=הצעה (מארח מציע מקום), 2=בקשה (אורח מחפש מקום)" },
                        ["sector"]       = new() { Type = "integer", Description = "שייכות דתית: 1=חרדי, 2=חסידי, 3=דתי-לאומי, 4=כללי" },
                        ["guestType"]    = new() { Type = "integer", Description = "סוג האורחים: 1=גברים, 2=נשים, 3=משפחה" },
                        ["distanceInKm"] = new() { Type = "number",  Description = "רדיוס חיפוש בקילומטרים מרכז העיר (ברירת מחדל 10)" },
                    }
                }
            }
        }
    };

    public AiSearchService(
        IConfiguration configuration,
        ILogger<AiSearchService> logger,
        IHostingListingService listingService)
    {
        _logger = logger;
        _listingService = listingService;
        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Gemini:ApiKey is not configured.");
        _modelId = configuration["Gemini:Model"] ?? "gemini-2.5-flash";
    }

    public async Task<SearchExtractResult> ExtractSearchParamsAsync(
        string sentence, CancellationToken cancellationToken = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(TimeSpan.FromSeconds(15));

        using var client = new Client(apiKey: _apiKey);

        var config = new GenerateContentConfig
        {
            SystemInstruction = BuildSystemInstruction(),
            Tools = new List<Tool> { SearchListingsTool },
            MaxOutputTokens = 200
        };

        var response = await client.Models.GenerateContentAsync(
            model: _modelId,
            contents: sentence,
            config: config,
            cancellationToken: cts.Token);

        var inputTokens  = response.UsageMetadata?.PromptTokenCount     ?? 0;
        var outputTokens = response.UsageMetadata?.CandidatesTokenCount ?? 0;
        _logger.LogInformation(
            "Gemini ExtractParams — model: {Model}, input: {In} tokens, output: {Out} tokens",
            _modelId, inputTokens, outputTokens);

        var parts = response.Candidates?[0].Content?.Parts;

        var funcPart = parts?.FirstOrDefault(p => p.FunctionCall != null);
        if (funcPart?.FunctionCall is { } call)
        {
            var argsJson = JsonSerializer.SerializeToElement(call.Args);
            return new SearchExtractResult(
                Params: new AiSearchParameters(
                    City:         TryGetString(argsJson, "city"),
                    Date:         TryGetString(argsJson, "date"),
                    Type:         TryGetInt(argsJson,    "type"),
                    Sector:       TryGetInt(argsJson,    "sector"),
                    GuestType:    TryGetInt(argsJson,    "guestType"),
                    NumOfGuests:  TryGetInt(argsJson,    "NumOfGuests"),
                    DistanceInKm: TryGetDouble(argsJson, "distanceInKm")),
                ClarifyingQuestion: null);
        }

        var text = parts?.FirstOrDefault(p => p.Text != null)?.Text
            ?? "לא הצלחתי להבין את הבקשה. אנא נסחי אחרת.";
        return new SearchExtractResult(Params: null, ClarifyingQuestion: text);
    }

    public async Task<SmartSearchResult> SmartSearchAsync(
        SmartSearchRequest request, CancellationToken cancellationToken = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(TimeSpan.FromSeconds(30));

        using var client = new Client(apiKey: _apiKey);

        var config = new GenerateContentConfig
        {
            SystemInstruction = BuildSystemInstruction(),
            Tools = new List<Tool> { SearchListingsTool },
            MaxOutputTokens = 500
        };

        // Reconstruct conversation history from previous turns, then add the new sentence
        var history = new List<Content>();
        if (request.History != null)
        {
            foreach (var turn in request.History)
                history.Add(new Content
                {
                    Role = turn.Role,
                    Parts = new List<Part> { new() { Text = turn.Text } }
                });
        }
        history.Add(new Content
        {
            Role = "user",
            Parts = new List<Part> { new() { Text = request.Sentence } }
        });

        IEnumerable<HostingListingResource> lastListings = [];
        int totalIn = 0, totalOut = 0;

        try
        {
        for (int round = 0; round < 3; round++)
        {
            _logger.LogInformation(
                "SmartSearch round {Round} — history: {Count} messages, model: {Model}",
                round, history.Count, _modelId);

            GenerateContentResponse response;
            try
            {
                response = await client.Models.GenerateContentAsync(
                    model: _modelId,
                    contents: history,
                    config: config,
                    cancellationToken: cts.Token);
            }
            catch (InvalidOperationException sdkEx)
                when (sdkEx.Message.Contains("'Number'") && sdkEx.Message.Contains("'Null'"))
            {
                _logger.LogWarning(
                    "SmartSearch round {Round}: SDK failed to parse response (null numeric field): {Message}",
                    round, sdkEx.Message);
                if (lastListings.Any())
                    return new SmartSearchResult(
                        $"נמצאו {lastListings.Count()} מקומות.",
                        lastListings, totalIn, totalOut);
                break;
            }

            try { totalIn  += response.UsageMetadata?.PromptTokenCount     ?? 0; } catch { }
            try { totalOut += response.UsageMetadata?.CandidatesTokenCount ?? 0; } catch { }

            if (response.Candidates == null || response.Candidates.Count == 0)
            {
                _logger.LogWarning("SmartSearch round {Round}: no candidates returned", round);
                break;
            }

            var modelContent = response.Candidates[0].Content;
            var parts = modelContent?.Parts;

            var funcPart = parts?.FirstOrDefault(p => p.FunctionCall != null);
            if (funcPart?.FunctionCall is { Name: "search_listings" } call)
            {
                _logger.LogInformation(
                    "SmartSearch round {Round}: FunctionCall search_listings received", round);

                var argsJson = call.Args != null
                    ? JsonSerializer.SerializeToElement(call.Args)
                    : JsonSerializer.SerializeToElement(new { });
                var validation = ParseAndValidate(argsJson);

                // Add a synthetic model placeholder to maintain user/model alternation
                // without putting the actual FunctionCall in history (SDK fails to re-serialize
                // it reliably across Gemini 2.5 thinking-mode responses).
                history.Add(new Content
                {
                    Role = "model",
                    Parts = new List<Part> { new() { Text = "מחפש לפי הפרמטרים..." } }
                });

                string resultMessage;
                if (validation.Errors.Count > 0)
                {
                    _logger.LogInformation(
                        "SmartSearch round {Round}: validation errors — {Errors}",
                        round, string.Join("; ", validation.Errors));
                    resultMessage = "הפרמטרים שחולצו לא תקינים: " + string.Join("; ", validation.Errors) +
                                    ". אנא תקן או שאל שאלת הבהרה.";
                }
                else
                {
                    lastListings = await _listingService.SearchAsync(
                        validation.Type, validation.Date, validation.Sector, validation.GuestType,
                        validation.NumGuests, null, null, validation.DistanceInKm, validation.City, null);

                    _logger.LogInformation(
                        "SmartSearch round {Round}: search done — city: {City}, date: {Date}, results: {Count}",
                        round, validation.City, validation.Date, lastListings.Count());

                    var count = lastListings.Count();
                    resultMessage = count > 0
                        ? $"תוצאות החיפוש: נמצאו {count} מקומות. ספק עכשיו תשובת טקסט סופית קצרה בעברית — אל תבצע חיפוש נוסף."
                        : "תוצאות החיפוש: לא נמצאו מקומות. ספק עכשיו תשובת טקסט סופית קצרה בעברית והצע להרחיב — אל תבצע חיפוש נוסף.";
                }

                history.Add(new Content
                {
                    Role = "user",
                    Parts = new List<Part> { new() { Text = resultMessage } }
                });
                continue;
            }

            var text = parts?.FirstOrDefault(p => p.Text != null)?.Text;
            if (text != null)
            {
                _logger.LogInformation(
                    "SmartSearch done — round: {Round}, model: {Model}, input: {In} tokens, output: {Out} tokens",
                    round, _modelId, totalIn, totalOut);
                return new SmartSearchResult(text, lastListings, totalIn, totalOut);
            }

            _logger.LogWarning(
                "SmartSearch round {Round}: response has neither FunctionCall nor Text", round);
            break;
        }

        _logger.LogWarning(
            "SmartSearch fallback — model: {Model}, input: {In} tokens, output: {Out} tokens",
            _modelId, totalIn, totalOut);
        var fallbackReply = lastListings.Any()
            ? $"נמצאו {lastListings.Count()} מקומות."
            : "לא נמצאו מקומות תואמים לחיפוש. ניתן לנסות להרחיב את הפרמטרים.";
        return new SmartSearchResult(fallbackReply, lastListings, totalIn, totalOut);
        } // end try
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(
                "SmartSearch timed out — model: {Model}, input: {In} tokens, output: {Out} tokens",
                _modelId, totalIn, totalOut);
            return new SmartSearchResult(
                "החיפוש לקח זמן רב מדי. אנא נסי שוב.",
                lastListings,
                totalIn,
                totalOut);
        }
        catch (Exception ex) when (ex is InvalidOperationException or HttpRequestException)
        {
            var isQuota = ex.Message.Contains("quota") || ex.Message.Contains("RESOURCE_EXHAUSTED") || ex.Message.Contains("429");
            _logger.LogError(ex,
                "SmartSearch API error (isQuota={IsQuota}): {Message}", isQuota, ex.Message);
            string msg;
            if (isQuota)
                msg = "המכסה היומית של ה-AI מוצתה. נסי שוב מאוחר יותר.";
            else if (lastListings.Any())
                msg = $"נמצאו {lastListings.Count()} מקומות.";
            else
                msg = "אירעה שגיאה בעיבוד התשובה. אנא נסחי את הבקשה מחדש.";
            return new SmartSearchResult(msg, lastListings, totalIn, totalOut);
        }
    }

    private static ValidationResult ParseAndValidate(JsonElement args)
    {
        if (args.ValueKind != JsonValueKind.Object)
            return new ValidationResult(null, null, null, null, null, null, null, new List<string>());

        var errors = new List<string>();

        ListingType? type = null;
        if (TryGetInt(args, "type") is int t)
        {
            if (Enum.IsDefined(typeof(ListingType), t))
                type = (ListingType)t;
            else
                errors.Add($"type: ערך לא חוקי ({t}). ערכים תקינים: 1=הצעה, 2=בקשה");
        }

        Sector? sector = null;
        if (TryGetInt(args, "sector") is int s)
        {
            if (Enum.IsDefined(typeof(Sector), s))
                sector = (Sector)s;
            else
                errors.Add($"sector: ערך לא חוקי ({s}). ערכים תקינים: 1=חרדי, 2=חסידי, 3=דתי-לאומי, 4=כללי");
        }

        GuestType? guestType = null;
        if (TryGetInt(args, "guestType") is int g)
        {
            if (Enum.IsDefined(typeof(GuestType), g))
                guestType = (GuestType)g;
            else
                errors.Add($"guestType: ערך לא חוקי ({g}). ערכים תקינים: 1=גברים, 2=נשים, 3=משפחה");
        }

        int? numGuests = null;
        if (TryGetInt(args, "NumOfGuests") is int n)
        {
            if (n > 0)
                numGuests = n;
            else
                errors.Add($"NumOfGuests: מספר האורחים חייב להיות חיובי (קיבלתי {n})");
        }

        double? distanceInKm = null;
        if (TryGetDouble(args, "distanceInKm") is double d)
        {
            if (d > 0)
                distanceInKm = d;
            else
                errors.Add($"distanceInKm: רדיוס החיפוש חייב להיות חיובי (קיבלתי {d})");
        }

        string? city = TryGetString(args, "city") is { Length: > 0 } c ? c.Trim() : null;

        DateTime? date = null;
        if (TryGetString(args, "date") is { } dateStr)
        {
            if (!DateTime.TryParse(dateStr, out var parsed))
                errors.Add($"date: פורמט תאריך לא תקין ({dateStr}). נדרש YYYY-MM-DD");
            else if (parsed.Date < TodayInIsrael())
                errors.Add($"date: תאריך עבר ({dateStr}). יש לספק תאריך מהיום ואילך");
            else
                date = parsed.Date;
        }

        return new ValidationResult(type, date, sector, guestType, numGuests, distanceInKm, city, errors);
    }

    private static DateTime TodayInIsrael()
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById("Israel Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;
        }
        catch
        {
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById("Asia/Jerusalem");
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;
            }
            catch
            {
                return DateTime.UtcNow.AddHours(2).Date;
            }
        }
    }

    private record ValidationResult(
        ListingType? Type,
        DateTime? Date,
        Sector? Sector,
        GuestType? GuestType,
        int? NumGuests,
        double? DistanceInKm,
        string? City,
        List<string> Errors
    );

    private static string? TryGetString(JsonElement j, string key) =>
        j.TryGetProperty(key, out var v) ? v.GetString() : null;

    private static int? TryGetInt(JsonElement j, string key) =>
        j.TryGetProperty(key, out var v) && v.TryGetInt32(out var n) ? n : null;

    private static double? TryGetDouble(JsonElement j, string key) =>
        j.TryGetProperty(key, out var v) && v.TryGetDouble(out var d) ? d : null;
}
