using System.ComponentModel.DataAnnotations;

namespace ClaimsPlatform.Api.Claims.Dtos;

/// <summary>Payload containing a claimant's information response.</summary>
public sealed record ProvideInfoRequest
{
    [Required]
    [MaxLength(4000)]
    public required string Note { get; init; }
}
