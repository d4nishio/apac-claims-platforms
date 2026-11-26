using System.ComponentModel.DataAnnotations;
using ClaimsPlatform.Api.Policies;

namespace ClaimsPlatform.Api.Claims;

public sealed class Claim
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string PolicyNumber { get; set; } = string.Empty;

    public Policy Policy { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string MarketCode { get; set; } = string.Empty;

    public LineOfBusiness LineOfBusiness { get; set; }

    public DateTimeOffset IncidentDate { get; set; }

    [Required]
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    public decimal EstimatedAmount { get; set; }

    public ClaimStatus Status { get; set; }

    [MaxLength(200)]
    public string? AssignedOfficer { get; set; }

    [MaxLength(4000)]
    public string? InfoRequestNote { get; set; }

    [MaxLength(4000)]
    public string? InfoResponseNote { get; set; }

    [MaxLength(4000)]
    public string? DecisionReason { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
