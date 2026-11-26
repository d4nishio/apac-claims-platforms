using ClaimsPlatform.Api.Audit;
using ClaimsPlatform.Api.Claims;
using ClaimsPlatform.Api.Policies;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPlatform.Api.Data;

public sealed class ClaimsDbContext(DbContextOptions<ClaimsDbContext> options) : DbContext(options)
{
    public DbSet<Policy> Policies => Set<Policy>();

    public DbSet<Claim> Claims => Set<Claim>();

    public DbSet<ClaimEventLog> ClaimEventLogs => Set<ClaimEventLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Policy>(entity =>
        {
            entity.HasKey(policy => policy.PolicyNumber);
            entity.Property(policy => policy.PolicyNumber).HasMaxLength(50);
            entity.Property(policy => policy.CoverageLimit).HasPrecision(18, 2);
            entity.Property(policy => policy.LineOfBusiness).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Claim>(entity =>
        {
            entity.HasKey(claim => claim.Id);
            entity.Property(claim => claim.PolicyNumber).HasMaxLength(50);
            entity.Property(claim => claim.MarketCode).HasMaxLength(20);
            entity.Property(claim => claim.LineOfBusiness).HasConversion<string>().HasMaxLength(20);
            entity.Property(claim => claim.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(claim => claim.EstimatedAmount).HasPrecision(18, 2);

            entity.HasOne(claim => claim.Policy)
                .WithMany(policy => policy.Claims)
                .HasForeignKey(claim => claim.PolicyNumber)
                .HasPrincipalKey(policy => policy.PolicyNumber)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(claim => claim.Status);
            entity.HasIndex(claim => claim.MarketCode);
            entity.HasIndex(claim => claim.AssignedOfficer);
        });

        modelBuilder.Entity<ClaimEventLog>(entity =>
        {
            entity.HasKey(log => log.Id);
            entity.Property(log => log.EventType).HasMaxLength(100);
            entity.HasIndex(log => log.ClaimId);
        });
    }
}
