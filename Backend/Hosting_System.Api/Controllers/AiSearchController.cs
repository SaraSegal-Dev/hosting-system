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

    [HttpPost("ping")]
    public async Task<IActionResult> Ping([FromBody] PingRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
            return BadRequest(new { message = "נא לספק טקסט לשליחה." });

        var result = await _aiSearchService.AskAsync(request.Prompt, cancellationToken);

        return Ok(new
        {
            reply = result.Reply,
            inputTokens = result.InputTokens,
            outputTokens = result.OutputTokens
        });
    }

    [HttpPost("extract")]
    public async Task<IActionResult> Extract([FromBody] PingRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
            return BadRequest(new { message = "נא לספק טקסט לחיפוש." });

        var result = await _aiSearchService.ExtractSearchParamsAsync(request.Prompt, cancellationToken);
        return Ok(result);
    }
}

public record PingRequest(string Prompt);
