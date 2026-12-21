using HostingSystem.Core.Resources;

namespace HostingSystem.Core.Services;

public interface IAiSearchService
{
    Task<SearchExtractResult> ExtractSearchParamsAsync(string sentence, CancellationToken cancellationToken = default);
    Task<SmartSearchResult> SmartSearchAsync(SmartSearchRequest request, CancellationToken cancellationToken = default);
}

public record AiSearchParameters(
    string? City,
    string? Date,         // ISO "YYYY-MM-DD"
    int? Type,            // ListingType: 1=Offer, 2=Request
    int? Sector,          // Sector: 1=frum, 2=Hasidic, 3=Religious, 4=General
    int? GuestType,       // GuestType: 1=Men, 2=Women, 3=Family
    int? NumOfGuests,
    double? DistanceInKm
);

// Params is set when Gemini called the tool; ClarifyingQuestion is set when it asked instead
public record SearchExtractResult(
    AiSearchParameters? Params,
    string? ClarifyingQuestion
);

public record ConversationTurn(string Role, string Text);

public record SmartSearchRequest(
    string Sentence,
    IEnumerable<ConversationTurn>? History = null
);

public record SmartSearchResult(
    string Reply,
    IEnumerable<HostingListingResource> Listings,
    int InputTokens,
    int OutputTokens
);
