using System.ComponentModel.DataAnnotations;
using ClaimsPlatform.Api.Policies;

namespace ClaimsPlatform.Api.Claims.Dtos;

/// <summary>Payload used to submit a new claim.</summary>
public sealed record CreateClaimRequest
{
    [Required]
    [MaxLength(50)]
    public required string PolicyNumber { get; init; }

    [Required]
    [MaxLength(20)]
    public required string MarketCode { get; init; }

    public required LineOfBusiness LineOfBusiness { get; init; }

    public required DateTimeOffset IncidentDate { get; init; }

    [Required]
    [MaxLength(4000)]
    public required string Description { get; init; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public required decimal EstimatedAmount { get; init; }
}
