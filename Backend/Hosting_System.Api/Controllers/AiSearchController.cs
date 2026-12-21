using HostingSystem.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Hosting_System.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiSearchController : ControllerBase
{
    private readonly IAiSearchService _aiSearchService;

    public AiSearchController(IAiSearchService aiSearchService)
    {
        _aiSearchService = aiSearchService;
    }

    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] SmartSearchRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Sentence))
            return BadRequest(new { message = "נא לספק טקסט לחיפוש." });

        var result = await _aiSearchService.SmartSearchAsync(request, cancellationToken);
        return Ok(new
        {
            reply = result.Reply,
            listings = result.Listings,
            inputTokens = result.InputTokens,
            outputTokens = result.OutputTokens
        });
    }
}
