using Microsoft.EntityFrameworkCore;
using TotalERP.Data;
using TotalERP.Enums;
using TotalERP.Models;

namespace TotalERP.Services;

public class VacationService(ApplicationDbContext db) : IVacationService
{
    public Task<List<VacationRequest>> GetMyRequestsAsync(string userId) =>
        db.VacationRequests
            .Include(v => v.ApprovedBy)
            .Where(v => v.UserId == userId)
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();

    public async Task<List<VacationRequest>> GetTeamPendingAsync(string managerId)
    {
        var teamIds = await db.Users
            .Where(u => u.ManagerId == managerId && u.IsActive)
            .Select(u => u.Id)
            .ToListAsync();

        return await db.VacationRequests
            .Include(v => v.User)
            .Where(v => teamIds.Contains(v.UserId) && v.Status == RequestStatus.Pending)
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();
    }

    public Task<List<VacationRequest>> GetAllAsync() =>
        db.VacationRequests
            .Include(v => v.User)
            .Include(v => v.ApprovedBy)
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();

    public Task<VacationBalance?> GetBalanceAsync(string userId, int year) =>
        db.VacationBalances.FirstOrDefaultAsync(vb => vb.UserId == userId && vb.Year == year);

    public async Task<VacationBalance> EnsureBalanceAsync(string userId, int year)
    {
        var balance = await GetBalanceAsync(userId, year);
        if (balance is null)
        {
            balance = new VacationBalance
            {
                UserId = userId,
                Year = year,
                AnnualBalance = 21,
                CasualBalance = 7,
                SickBalance = 14
            };
            db.VacationBalances.Add(balance);
            await db.SaveChangesAsync();
        }
        return balance;
    }

    public async Task SetBalanceAsync(string userId, int year, decimal annual, decimal casual, decimal sick)
    {
        var balance = await EnsureBalanceAsync(userId, year);
        balance.AnnualBalance = annual;
        balance.CasualBalance = casual;
        balance.SickBalance = sick;
        await db.SaveChangesAsync();
    }

    public async Task<(bool success, string error)> RequestAsync(
        string userId, VacationType type, DateTime startDate, DateTime endDate, string? reason)
    {
        if (endDate < startDate)
            return (false, "End date must be after start date.");

        int days = (int)(endDate.Date - startDate.Date).TotalDays + 1;
        int year = startDate.Year;

        var balance = await EnsureBalanceAsync(userId, year);

        decimal available = type switch
        {
            VacationType.Annual => balance.AnnualBalance,
            VacationType.Casual => balance.CasualBalance,
            VacationType.Sick   => balance.SickBalance,
            _ => 0
        };

        if (days > available)
            return (false, $"Insufficient balance. Available: {available} days, Requested: {days} days.");

        var request = new VacationRequest
        {
            UserId = userId,
            Type = type,
            StartDate = startDate.Date,
            EndDate = endDate.Date,
            Days = days,
            Reason = reason,
            Status = RequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        db.VacationRequests.Add(request);
        await db.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<bool> ApproveAsync(int id, string managerId)
    {
        var request = await db.VacationRequests.FindAsync(id);
        if (request is null || request.Status != RequestStatus.Pending) return false;

        var balance = await EnsureBalanceAsync(request.UserId, request.StartDate.Year);

        // Deduct balance
        switch (request.Type)
        {
            case VacationType.Annual: balance.AnnualBalance -= request.Days; break;
            case VacationType.Casual: balance.CasualBalance -= request.Days; break;
            case VacationType.Sick:   balance.SickBalance   -= request.Days; break;
        }

        request.Status = RequestStatus.Approved;
        request.ApprovedById = managerId;
        request.ApprovedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RejectAsync(int id, string managerId, string note)
    {
        var request = await db.VacationRequests.FindAsync(id);
        if (request is null || request.Status != RequestStatus.Pending) return false;

        request.Status = RequestStatus.Rejected;
        request.ApprovedById = managerId;
        request.ApprovedAt = DateTime.UtcNow;
        request.ManagerNote = note;

        await db.SaveChangesAsync();
        return true;
    }

    public Task<List<VacationBalance>> GetAllBalancesAsync(int year) =>
        db.VacationBalances
            .Include(vb => vb.User)
            .Where(vb => vb.Year == year)
            .ToListAsync();
}
