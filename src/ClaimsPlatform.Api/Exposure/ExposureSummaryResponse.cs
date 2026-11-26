using ClaimsPlatform.Api.Policies;

namespace ClaimsPlatform.Api.Exposure;

/// <summary>Summarizes open claim exposure for one market and line of business.</summary>
public sealed record ExposureSummaryResponse(
    string MarketCode,
    LineOfBusiness LineOfBusiness,
    int OpenClaimCount,
    decimal OpenEstimatedAmount);
