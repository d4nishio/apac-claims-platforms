using System.ComponentModel.DataAnnotations;

namespace ClaimsPlatform.Api.Claims.Dtos;

/// <summary>Payload used to settle or reject a claim.</summary>
public sealed record ClaimDecisionRequest
{
    [Required]
    [RegularExpression("(?i)^(settle|reject)$")]
    public required string Decision { get; init; }

    [Required]
    [MaxLength(4000)]
    public required string Reason { get; init; }
}
