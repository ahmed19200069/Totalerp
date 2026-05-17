using Microsoft.EntityFrameworkCore;
using TotalERP.Data;
using TotalERP.Enums;
using TotalERP.Models;

namespace TotalERP.Services;

public class PaymentPermissionService(ApplicationDbContext db) : IPaymentPermissionService
{
    public Task<List<PaymentPermission>> GetAllAsync() =>
        db.PaymentPermissions
            .Include(p => p.Project)
            .Include(p => p.CreatedBy)
            .Include(p => p.ApprovedBy)
            .Include(p => p.Attachments)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public Task<List<PaymentPermission>> GetByProjectAsync(int projectId) =>
        db.PaymentPermissions
            .Include(p => p.CreatedBy)
            .Include(p => p.Attachments)
            .Where(p => p.ProjectId == projectId)
            .OrderByDescending(p => p.Date)
            .ToListAsync();

    public Task<PaymentPermission?> GetByIdAsync(int id) =>
        db.PaymentPermissions
            .Include(p => p.Project)
            .Include(p => p.CreatedBy)
            .Include(p => p.ApprovedBy)
            .Include(p => p.Attachments).ThenInclude(a => a.UploadedBy)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<PaymentPermission> CreateAsync(PaymentPermission permission)
    {
        permission.PermissionNumber = await GeneratePermissionNumberAsync();
        permission.CreatedAt = DateTime.UtcNow;
        db.PaymentPermissions.Add(permission);
        await db.SaveChangesAsync();
        return permission;
    }

    public async Task<PaymentPermission> UpdateAsync(PaymentPermission permission)
    {
        db.PaymentPermissions.Update(permission);
        await db.SaveChangesAsync();
        return permission;
    }

    public async Task<bool> ApproveAsync(int id, string approverId)
    {
        var pp = await db.PaymentPermissions.FindAsync(id);
        if (pp is null || pp.Status == RequestStatus.Approved) return false;

        pp.Status = RequestStatus.Approved;
        pp.ApprovedById = approverId;
        pp.ApprovedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RejectAsync(int id, string approverId, string reason)
    {
        var pp = await db.PaymentPermissions.FindAsync(id);
        if (pp is null || pp.Status == RequestStatus.Approved) return false;

        pp.Status = RequestStatus.Rejected;
        pp.ApprovedById = approverId;
        pp.ApprovedAt = DateTime.UtcNow;
        pp.RejectionReason = reason;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task DeleteAsync(int id)
    {
        var pp = await db.PaymentPermissions.FindAsync(id);
        if (pp is not null)
        {
            db.PaymentPermissions.Remove(pp);
            await db.SaveChangesAsync();
        }
    }

    public async Task<string> GeneratePermissionNumberAsync()
    {
        int year = DateTime.Now.Year;
        int count = await db.PaymentPermissions.CountAsync(p => p.CreatedAt.Year == year) + 1;
        return $"PP-{year}-{count:D5}";
    }
}
