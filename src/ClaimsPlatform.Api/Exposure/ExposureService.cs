using ClaimsPlatform.Api.Claims;
using ClaimsPlatform.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPlatform.Api.Exposure;

public sealed class ExposureService(ClaimsDbContext db)
{
    public async Task<IReadOnlyList<ExposureSummaryResponse>> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var openClaims = await db.Claims
            .AsNoTracking()
            .Where(claim => claim.Status != ClaimStatus.Settled && claim.Status != ClaimStatus.Rejected)
            .Select(claim => new
            {
                claim.MarketCode,
                claim.LineOfBusiness,
                claim.EstimatedAmount
            })
            .ToListAsync(cancellationToken);

        var summary = openClaims
            .GroupBy(claim => new { claim.MarketCode, claim.LineOfBusiness })
            .Select(group => new ExposureSummaryResponse(
                group.Key.MarketCode,
                group.Key.LineOfBusiness,
                group.Count(),
                group.Sum(claim => claim.EstimatedAmount)))
            .OrderBy(item => item.MarketCode)
            .ThenBy(item => item.LineOfBusiness)
            .ToList();

        return summary;
    }
}
