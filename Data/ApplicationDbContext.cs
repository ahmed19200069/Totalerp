using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TotalERP.Models;

namespace TotalERP.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Job> Jobs { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Productivity> Productivities { get; set; }
    public DbSet<VacationBalance> VacationBalances { get; set; }
    public DbSet<VacationRequest> VacationRequests { get; set; }
    public DbSet<PaymentPermission> PaymentPermissions { get; set; }
    public DbSet<Attachment> Attachments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ApplicationUser self-reference (Manager -> Subordinates)
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Manager)
            .WithMany(u => u.Subordinates)
            .HasForeignKey(u => u.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        // ApplicationUser -> Job
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Job)
            .WithMany(j => j.Users)
            .HasForeignKey(u => u.JobId)
            .OnDelete(DeleteBehavior.SetNull);

        // ApplicationUser -> Department
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Department)
            .WithMany(d => d.Users)
            .HasForeignKey(u => u.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Department -> Manager (ApplicationUser)
        builder.Entity<Department>()
            .HasOne(d => d.Manager)
            .WithMany()
            .HasForeignKey(d => d.ManagerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Project -> Department
        builder.Entity<Project>()
            .HasOne(p => p.Department)
            .WithMany(d => d.Projects)
            .HasForeignKey(p => p.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Project -> CreatedBy
        builder.Entity<Project>()
            .HasOne(p => p.CreatedBy)
            .WithMany()
            .HasForeignKey(p => p.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Productivity -> User
        builder.Entity<Productivity>()
            .HasOne(pr => pr.User)
            .WithMany(u => u.Productivities)
            .HasForeignKey(pr => pr.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Productivity -> Project
        builder.Entity<Productivity>()
            .HasOne(pr => pr.Project)
            .WithMany(p => p.Productivities)
            .HasForeignKey(pr => pr.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Productivity -> ApprovedBy
        builder.Entity<Productivity>()
            .HasOne(pr => pr.ApprovedBy)
            .WithMany()
            .HasForeignKey(pr => pr.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        // VacationBalance -> User (one-to-one per year)
        builder.Entity<VacationBalance>()
            .HasOne(vb => vb.User)
            .WithOne(u => u.VacationBalance)
            .HasForeignKey<VacationBalance>(vb => vb.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<VacationBalance>()
            .HasIndex(vb => new { vb.UserId, vb.Year })
            .IsUnique();

        // VacationRequest -> User
        builder.Entity<VacationRequest>()
            .HasOne(vr => vr.User)
            .WithMany(u => u.VacationRequests)
            .HasForeignKey(vr => vr.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // VacationRequest -> ApprovedBy
        builder.Entity<VacationRequest>()
            .HasOne(vr => vr.ApprovedBy)
            .WithMany()
            .HasForeignKey(vr => vr.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        // PaymentPermission -> Project
        builder.Entity<PaymentPermission>()
            .HasOne(pp => pp.Project)
            .WithMany(p => p.PaymentPermissions)
            .HasForeignKey(pp => pp.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // PaymentPermission -> CreatedBy
        builder.Entity<PaymentPermission>()
            .HasOne(pp => pp.CreatedBy)
            .WithMany()
            .HasForeignKey(pp => pp.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        // PaymentPermission -> ApprovedBy
        builder.Entity<PaymentPermission>()
            .HasOne(pp => pp.ApprovedBy)
            .WithMany()
            .HasForeignKey(pp => pp.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Attachment -> PaymentPermission
        builder.Entity<Attachment>()
            .HasOne(a => a.PaymentPermission)
            .WithMany(pp => pp.Attachments)
            .HasForeignKey(a => a.PaymentPermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Attachment -> UploadedBy
        builder.Entity<Attachment>()
            .HasOne(a => a.UploadedBy)
            .WithMany()
            .HasForeignKey(a => a.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);

        // PaymentPermission unique index on PermissionNumber
        builder.Entity<PaymentPermission>()
            .HasIndex(pp => pp.PermissionNumber)
            .IsUnique();
    }
}
