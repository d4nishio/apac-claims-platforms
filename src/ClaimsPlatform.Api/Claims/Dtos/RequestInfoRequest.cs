using System.ComponentModel.DataAnnotations;

namespace ClaimsPlatform.Api.Claims.Dtos;

/// <summary>Payload used to request additional claimant information.</summary>
public sealed record RequestInfoRequest
{
    [Required]
    [MaxLength(4000)]
    public required string Note { get; init; }
}
