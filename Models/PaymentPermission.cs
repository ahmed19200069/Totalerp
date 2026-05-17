using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TotalERP.Enums;

namespace TotalERP.Models;

public class PaymentPermission
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string PermissionNumber { get; set; } = string.Empty;  // PP-YYYY-NNNNN

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public PaymentType Type { get; set; }  // Expense(صرف) / Receipt(قبض)

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required, MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public string CreatedById { get; set; } = string.Empty;
    public ApplicationUser CreatedBy { get; set; } = null!;

    public string? ApprovedById { get; set; }
    public ApplicationUser? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Attachment> Attachments { get; set; } = [];
}
