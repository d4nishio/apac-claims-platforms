using ClaimsPlatform.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPlatform.Api.Policies;

[ApiController]
[Route("api/policies")]
public sealed class PoliciesController(ClaimsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var policies = await db.Policies
            .AsNoTracking()
            .Select(policy => new
            {
                policy.PolicyNumber,
                policy.ClaimantName,
                policy.MarketCode,
                policy.LineOfBusiness,
                policy.CoverageLimit
            })
            .ToListAsync(cancellationToken);

        return Ok(policies);
    }
}
