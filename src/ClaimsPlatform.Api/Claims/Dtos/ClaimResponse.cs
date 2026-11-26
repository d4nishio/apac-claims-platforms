using ClaimsPlatform.Api.Policies;

namespace ClaimsPlatform.Api.Claims.Dtos;

/// <summary>Represents a claim returned by the API.</summary>
public sealed record ClaimResponse(
    Guid Id,
    string PolicyNumber,
    string MarketCode,
    LineOfBusiness LineOfBusiness,
    DateTimeOffset IncidentDate,
    string Description,
    decimal EstimatedAmount,
    ClaimStatus Status,
    string? AssignedOfficer,
    string? InfoRequestNote,
    string? InfoResponseNote,
    string? DecisionReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
