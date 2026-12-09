namespace HostingSystem.Core.Services;

public interface IAiSearchService
{
    Task<AiSearchResult> AskAsync(string prompt, CancellationToken cancellationToken = default);
}

public record AiSearchResult(string Reply, int InputTokens, int OutputTokens);
