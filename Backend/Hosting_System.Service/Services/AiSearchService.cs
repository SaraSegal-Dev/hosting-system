using System.Text.Json;
using Google.GenAI;
using Google.GenAI.Types;
using HostingSystem.Core.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace HostingSystem.Service.Services;

public class AiSearchService : IAiSearchService
{
    private readonly ILogger<AiSearchService> _logger;
    private readonly string _apiKey;
    private readonly string _modelId;

    private static Content BuildSystemInstruction() => new()
    {
        Parts = new List<Part>
        {
            new() { Text =
                "אתה עוזר חיפוש בפלטפורמת אירוח לקהל שומר תורה ומצוות. " +
                "ענה בעברית בתמצות ובנימוס. אל תמציא מידע שאינו קיים. " +
                $"התאריך של היום הוא {DateTime.Today:yyyy-MM-dd}. " +
                "כאשר מקבלת בקשת חיפוש, תמיד קרא לכלי search_listings עם כל המידע שניתן לחלץ. " +
                "אם חסר מידע — השאר את אותם שדות כ-null, אל תמציא ערכים." }
        }
    };

    private static readonly Tool SearchListingsTool = new()
    {
        FunctionDeclarations = new List<FunctionDeclaration>
        {
            new FunctionDeclaration
            {
                Name = "search_listings",
                Description = "חולץ פרמטרי חיפוש ממשפט חופשי בעברית ומריץ חיפוש מודעות אירוח",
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

    public AiSearchService(IConfiguration configuration, ILogger<AiSearchService> logger)
    {
        _logger = logger;
        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Gemini:ApiKey is not configured.");
        _modelId = configuration["Gemini:Model"] ?? "gemini-2.5-flash";
    }

    public async Task<AiSearchResult> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(TimeSpan.FromSeconds(15));

        using var client = new Client(apiKey: _apiKey);

        var config = new GenerateContentConfig
        {
            SystemInstruction = BuildSystemInstruction(),
            MaxOutputTokens = 500
        };

        var response = await client.Models.GenerateContentAsync(
            model: _modelId,
            contents: prompt,
            config: config,
            cancellationToken: cts.Token);

        var inputTokens = response.UsageMetadata?.PromptTokenCount ?? 0;
        var outputTokens = response.UsageMetadata?.CandidatesTokenCount ?? 0;

        _logger.LogInformation(
            "Gemini call — model: {Model}, input: {Input} tokens, output: {Output} tokens",
            _modelId, inputTokens, outputTokens);

        return new AiSearchResult(
            Reply: response.Text ?? string.Empty,
            InputTokens: inputTokens,
            OutputTokens: outputTokens);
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

        // Gemini chose to ask a clarifying question instead of calling the tool
        var text = parts?.FirstOrDefault(p => p.Text != null)?.Text
            ?? "לא הצלחתי להבין את הבקשה. אנא נסחי אחרת.";
        return new SearchExtractResult(Params: null, ClarifyingQuestion: text);
    }

    private static string? TryGetString(JsonElement j, string key) =>
        j.TryGetProperty(key, out var v) ? v.GetString() : null;

    private static int? TryGetInt(JsonElement j, string key) =>
        j.TryGetProperty(key, out var v) && v.TryGetInt32(out var n) ? n : null;

    private static double? TryGetDouble(JsonElement j, string key) =>
        j.TryGetProperty(key, out var v) && v.TryGetDouble(out var d) ? d : null;
}
