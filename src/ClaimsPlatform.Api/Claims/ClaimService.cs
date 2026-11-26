using ClaimsPlatform.Api.Claims.Dtos;
using ClaimsPlatform.Api.Data;
using ClaimsPlatform.Api.Errors;
using ClaimsPlatform.Api.Messaging;
using ClaimsPlatform.Api.Policies;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPlatform.Api.Claims;

public sealed class ClaimService(ClaimsDbContext db, IKafkaProducer kafkaProducer)
{
    public async Task<ClaimResponse> CreateAsync(CreateClaimRequest request, CancellationToken cancellationToken)
    {
        var policy = await db.Policies
            .SingleOrDefaultAsync(policy => policy.PolicyNumber == request.PolicyNumber, cancellationToken);

        if (policy is null)
        {
            throw new ApiException(404, $"Policy '{request.PolicyNumber}' was not found.");
        }

        if (!string.Equals(policy.MarketCode, request.MarketCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new ApiException(400, "The claim market code does not match the policy market code.");
        }

        if (policy.LineOfBusiness != request.LineOfBusiness)
        {
            throw new ApiException(400, "The claim line of business does not match the policy line of business.");
        }

        if (request.EstimatedAmount > policy.CoverageLimit)
        {
            throw new ApiException(400, "The estimated amount exceeds the policy coverage limit.");
        }

        var now = DateTimeOffset.UtcNow;
        var claim = new Claim
        {
            Id = Guid.NewGuid(),
            PolicyNumber = policy.PolicyNumber,
            MarketCode = policy.MarketCode,
            LineOfBusiness = policy.LineOfBusiness,
            IncidentDate = request.IncidentDate.ToUniversalTime(),
            Description = request.Description.Trim(),
            EstimatedAmount = request.EstimatedAmount,
            Status = ClaimStatus.Submitted,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Claims.Add(claim);
        await db.SaveChangesAsync(cancellationToken);

        await kafkaProducer.PublishAsync(new ClaimEventMessage(
            "ClaimSubmitted",
            claim.Id,
            $"Claim {claim.Id} was submitted for policy {claim.PolicyNumber}.",
            now), cancellationToken);

        return Map(claim);
    }

    public async Task<IReadOnlyList<ClaimResponse>> GetAllAsync(
        ClaimStatus? status,
        string? marketCode,
        LineOfBusiness? lineOfBusiness,
        string? assignedOfficer,
        CancellationToken cancellationToken)
    {
        var query = db.Claims.AsNoTracking().AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(claim => claim.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(marketCode))
        {
            query = query.Where(claim => claim.MarketCode == marketCode.Trim().ToUpperInvariant());
        }

        if (lineOfBusiness.HasValue)
        {
            query = query.Where(claim => claim.LineOfBusiness == lineOfBusiness.Value);
        }

        if (!string.IsNullOrWhiteSpace(assignedOfficer))
        {
            query = query.Where(claim => claim.AssignedOfficer == assignedOfficer.Trim());
        }

        var claims = await query
            .OrderByDescending(claim => claim.CreatedAt)
            .ToListAsync(cancellationToken);

        return claims.Select(Map).ToList();
    }

    public async Task<ClaimResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var claim = await db.Claims
            .AsNoTracking()
            .SingleOrDefaultAsync(claim => claim.Id == id, cancellationToken);

        return claim is null
            ? throw new ApiException(404, $"Claim '{id}' was not found.")
            : Map(claim);
    }

    public async Task<ClaimResponse> RequestInfoAsync(Guid id, RequestInfoRequest request, CancellationToken cancellationToken)
    {
        var claim = await FindClaimAsync(id, cancellationToken);

        if (claim.Status is not (ClaimStatus.Submitted or ClaimStatus.UnderReview))
        {
            throw new ApiException(400, $"Information cannot be requested when the claim status is {claim.Status}.");
        }

        var now = DateTimeOffset.UtcNow;
        claim.Status = ClaimStatus.InfoRequested;
        claim.InfoRequestNote = request.Note.Trim();
        claim.InfoResponseNote = null;
        claim.UpdatedAt = now;

        await db.SaveChangesAsync(cancellationToken);

        await kafkaProducer.PublishAsync(new ClaimEventMessage(
            "ClaimInfoRequested",
            claim.Id,
            $"Information was requested for claim {claim.Id}: {claim.InfoRequestNote}",
            now), cancellationToken);

        return Map(claim);
    }

    public async Task<ClaimResponse> ProvideInfoAsync(Guid id, ProvideInfoRequest request, CancellationToken cancellationToken)
    {
        var claim = await FindClaimAsync(id, cancellationToken);

        if (claim.Status != ClaimStatus.InfoRequested)
        {
            throw new ApiException(400, "Information can only be provided when the claim is in InfoRequested status.");
        }

        var now = DateTimeOffset.UtcNow;
        claim.Status = ClaimStatus.UnderReview;
        claim.InfoResponseNote = request.Note.Trim();
        claim.UpdatedAt = now;

        await db.SaveChangesAsync(cancellationToken);

        await kafkaProducer.PublishAsync(new ClaimEventMessage(
            "ClaimInfoProvided",
            claim.Id,
            $"Information was provided for claim {claim.Id}: {claim.InfoResponseNote}",
            now), cancellationToken);

        return Map(claim);
    }

    public async Task<ClaimResponse> DecideAsync(Guid id, ClaimDecisionRequest request, CancellationToken cancellationToken)
    {
        var claim = await FindClaimAsync(id, cancellationToken);

        if (claim.Status != ClaimStatus.UnderReview)
        {
            throw new ApiException(400, $"A decision cannot be made while the claim status is {claim.Status}.");
        }

        ClaimStatus newStatus;
        string eventType;

        if (request.Decision.Equals("settle", StringComparison.OrdinalIgnoreCase))
        {
            newStatus = ClaimStatus.Settled;
            eventType = "ClaimSettled";
        }
        else if (request.Decision.Equals("reject", StringComparison.OrdinalIgnoreCase))
        {
            newStatus = ClaimStatus.Rejected;
            eventType = "ClaimRejected";
        }
        else
        {
            throw new ApiException(400, "Decision must be either 'settle' or 'reject'.");
        }

        var now = DateTimeOffset.UtcNow;
        claim.Status = newStatus;
        claim.DecisionReason = request.Reason.Trim();
        claim.UpdatedAt = now;

        await db.SaveChangesAsync(cancellationToken);

        await kafkaProducer.PublishAsync(new ClaimEventMessage(
            eventType,
            claim.Id,
            $"Claim {claim.Id} was {newStatus.ToString().ToLowerInvariant()}: {claim.DecisionReason}",
            now), cancellationToken);

        return Map(claim);
    }

    private async Task<Claim> FindClaimAsync(Guid id, CancellationToken cancellationToken)
    {
        return await db.Claims.SingleOrDefaultAsync(claim => claim.Id == id, cancellationToken)
            ?? throw new ApiException(404, $"Claim '{id}' was not found.");
    }

    private static ClaimResponse Map(Claim claim)
    {
        return new ClaimResponse(
            claim.Id,
            claim.PolicyNumber,
            claim.MarketCode,
            claim.LineOfBusiness,
            claim.IncidentDate,
            claim.Description,
            claim.EstimatedAmount,
            claim.Status,
            claim.AssignedOfficer,
            claim.InfoRequestNote,
            claim.InfoResponseNote,
            claim.DecisionReason,
            claim.CreatedAt,
            claim.UpdatedAt);
    }
}
