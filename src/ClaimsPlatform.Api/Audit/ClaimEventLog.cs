using System.ComponentModel.DataAnnotations;

namespace ClaimsPlatform.Api.Audit;

public sealed class ClaimEventLog
{
    [Key]
    public long Id { get; set; }

    public Guid ClaimId { get; set; }

    [Required]
    [MaxLength(100)]
    public string EventType { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string Summary { get; set; } = string.Empty;

    public DateTimeOffset OccurredAt { get; set; }
}
