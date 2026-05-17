using System.ComponentModel.DataAnnotations;
using TotalERP.Enums;

namespace TotalERP.Models;

public class VacationRequest
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public VacationType Type { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int Days { get; set; }  // calculated

    [MaxLength(1000)]
    public string? Reason { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public string? ApprovedById { get; set; }
    public ApplicationUser? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }

    [MaxLength(500)]
    public string? ManagerNote { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
