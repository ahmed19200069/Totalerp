using System.ComponentModel.DataAnnotations;

namespace TotalERP.Models;

public class Job
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public ICollection<ApplicationUser> Users { get; set; } = [];
}
