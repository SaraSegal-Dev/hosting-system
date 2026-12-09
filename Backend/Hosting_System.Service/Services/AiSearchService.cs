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

    private static readonly Content SystemInstruction = new()
    {
        Parts = new List<Part>
        {
            new() { Text =
                "אתה עוזר חיפוש בפלטפורמת אירוח לקהל שומר תורה ומצוות. " +
                "ענה בעברית בתמצות ובנימוס. אל תמציא מידע שאינו קיים." }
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
            SystemInstruction = SystemInstruction,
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
}
