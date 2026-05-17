using System.ComponentModel.DataAnnotations;

namespace TotalERP.Models;

public class Attachment
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string EntityType { get; set; } = string.Empty;  // "PaymentPermission", etc.

    public int EntityId { get; set; }

    [MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string StoredFileName { get; set; } = string.Empty;  // GUID-based

    [MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;

    public long FileSize { get; set; }

    [MaxLength(100)]
    public string MimeType { get; set; } = string.Empty;

    public string UploadedById { get; set; } = string.Empty;
    public ApplicationUser UploadedBy { get; set; } = null!;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation for PaymentPermission
    public int? PaymentPermissionId { get; set; }
    public PaymentPermission? PaymentPermission { get; set; }
}
