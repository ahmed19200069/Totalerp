using System.ComponentModel.DataAnnotations.Schema;

namespace TotalERP.Models;

public class VacationBalance
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public int Year { get; set; }

    [Column(TypeName = "decimal(5,1)")]
    public decimal AnnualBalance { get; set; }   // days

    [Column(TypeName = "decimal(5,1)")]
    public decimal CasualBalance { get; set; }

    [Column(TypeName = "decimal(5,1)")]
    public decimal SickBalance { get; set; }
}
