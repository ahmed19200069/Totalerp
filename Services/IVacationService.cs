using TotalERP.Enums;
using TotalERP.Models;

namespace TotalERP.Services;

public interface IVacationService
{
    Task<List<VacationRequest>> GetMyRequestsAsync(string userId);
    Task<List<VacationRequest>> GetTeamPendingAsync(string managerId);
    Task<List<VacationRequest>> GetAllAsync();
    Task<VacationBalance?> GetBalanceAsync(string userId, int year);
    Task<VacationBalance> EnsureBalanceAsync(string userId, int year);
    Task SetBalanceAsync(string userId, int year, decimal annual, decimal casual, decimal sick);
    Task<(bool success, string error)> RequestAsync(string userId, VacationType type, DateTime startDate, DateTime endDate, string? reason);
    Task<bool> ApproveAsync(int id, string managerId);
    Task<bool> RejectAsync(int id, string managerId, string note);
    Task<List<VacationBalance>> GetAllBalancesAsync(int year);
}
