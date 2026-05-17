using System.ComponentModel.DataAnnotations;

namespace TotalERP.Models;

public class Department
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public string? ManagerId { get; set; }
    public ApplicationUser? Manager { get; set; }

    public ICollection<ApplicationUser> Users { get; set; } = [];
    public ICollection<Project> Projects { get; set; } = [];
}
