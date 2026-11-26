using ClaimsPlatform.Api.Data;
using ClaimsPlatform.Api.Policies;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPlatform.Api.Seeding;

public static class PolicySeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ClaimsDbContext>();

        await db.Database.EnsureCreatedAsync(cancellationToken);

        var policies = new[]
        {
            new Policy
            {
                PolicyNumber = "MOTOR-SG-001",
                ClaimantName = "Alex Tan",
                MarketCode = "SG",
                LineOfBusiness = LineOfBusiness.Motor,
                CoverageLimit = 100000m
            },
            new Policy
            {
                PolicyNumber = "PROPERTY-HK-001",
                ClaimantName = "Morgan Lee",
                MarketCode = "HK",
                LineOfBusiness = LineOfBusiness.Property,
                CoverageLimit = 250000m
            },
            new Policy
            {
                PolicyNumber = "MOTOR-AU-001",
                ClaimantName = "Jamie Wilson",
                MarketCode = "AU",
                LineOfBusiness = LineOfBusiness.Motor,
                CoverageLimit = 150000m
            }
        };

        foreach (var seed in policies)
        {
            var existing = await db.Policies
                .SingleOrDefaultAsync(policy => policy.PolicyNumber == seed.PolicyNumber, cancellationToken);

            if (existing is null)
            {
                db.Policies.Add(seed);
            }
            else
            {
                existing.ClaimantName = seed.ClaimantName;
                existing.MarketCode = seed.MarketCode;
                existing.LineOfBusiness = seed.LineOfBusiness;
                existing.CoverageLimit = seed.CoverageLimit;
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
