using System.ComponentModel.DataAnnotations;

namespace ClaimsPlatform.Api.Policies;

public sealed class Policy
{
    [Key]
    [MaxLength(50)]
    public string PolicyNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string ClaimantName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string MarketCode { get; set; } = string.Empty;

    public LineOfBusiness LineOfBusiness { get; set; }

    public decimal CoverageLimit { get; set; }

    public ICollection<Claims.Claim> Claims { get; set; } = new List<Claims.Claim>();
}
