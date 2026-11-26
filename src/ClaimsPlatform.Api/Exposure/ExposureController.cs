using Microsoft.AspNetCore.Mvc;

namespace ClaimsPlatform.Api.Exposure;

[ApiController]
[Route("api/exposure")]
public sealed class ExposureController(ExposureService exposureService) : ControllerBase
{
    [HttpGet("summary")]
    [ProducesResponseType<IReadOnlyList<ExposureSummaryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ExposureSummaryResponse>>> GetSummary(
        CancellationToken cancellationToken)
    {
        var summary = await exposureService.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }
}
