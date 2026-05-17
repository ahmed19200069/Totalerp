using Microsoft.EntityFrameworkCore;
using TotalERP.Data;
using TotalERP.Enums;
using TotalERP.Models;

namespace TotalERP.Services;

public class ProductivityService(ApplicationDbContext db) : IProductivityService
{
    public Task<List<Productivity>> GetMyProductivityAsync(string userId, int month, int year) =>
        db.Productivities
            .Include(p => p.Project)
            .Include(p => p.ApprovedBy)
            .Where(p => p.UserId == userId && p.Date.Month == month && p.Date.Year == year)
            .OrderByDescending(p => p.Date)
            .ToListAsync();

    public async Task<List<Productivity>> GetTeamPendingAsync(string managerId)
    {
        var teamIds = await db.Users
            .Where(u => u.ManagerId == managerId && u.IsActive)
            .Select(u => u.Id)
            .ToListAsync();

        return await db.Productivities
            .Include(p => p.User)
            .Include(p => p.Project)
            .Where(p => teamIds.Contains(p.UserId) && p.Status == RequestStatus.Pending)
            .OrderByDescending(p => p.Date)
            .ToListAsync();
    }

    public Task<List<Productivity>> GetByProjectAsync(int projectId) =>
        db.Productivities
            .Include(p => p.User)
            .Where(p => p.ProjectId == projectId && p.Status == RequestStatus.Approved)
            .OrderByDescending(p => p.Date)
            .ToListAsync();

    public async Task<Productivity> RegisterAsync(string userId, int projectId, DateTime date, decimal hours, string? description)
    {
        var user = await db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException("User not found.");

        var entry = new Productivity
        {
            UserId = userId,
            ProjectId = projectId,
            Date = date.Date,
            Hours = hours,
            Description = description,
            Cost = hours * user.HourlyRate,
            Status = RequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        db.Productivities.Add(entry);
        await db.SaveChangesAsync();
        return entry;
    }

    public async Task<bool> ApproveAsync(int id, string managerId)
    {
        var entry = await db.Productivities.FindAsync(id);
        if (entry is null || entry.Status != RequestStatus.Pending) return false;

        entry.Status = RequestStatus.Approved;
        entry.ApprovedById = managerId;
        entry.ApprovedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RejectAsync(int id, string managerId, string reason)
    {
        var entry = await db.Productivities.FindAsync(id);
        if (entry is null || entry.Status != RequestStatus.Pending) return false;

        entry.Status = RequestStatus.Rejected;
        entry.ApprovedById = managerId;
        entry.ApprovedAt = DateTime.UtcNow;
        entry.RejectionReason = reason;
        await db.SaveChangesAsync();
        return true;
    }

    public Task<decimal> GetProjectCostAsync(int projectId) =>
        db.Productivities
            .Where(p => p.ProjectId == projectId && p.Status == RequestStatus.Approved)
            .SumAsync(p => p.Cost);

    public Task<bool> HasEntryForDateAsync(string userId, int projectId, DateTime date) =>
        db.Productivities.AnyAsync(p =>
            p.UserId == userId &&
            p.ProjectId == projectId &&
            p.Date == date.Date);
}
