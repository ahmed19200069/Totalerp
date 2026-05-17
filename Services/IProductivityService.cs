using TotalERP.Models;

namespace TotalERP.Services;

public interface IProductivityService
{
    Task<List<Productivity>> GetMyProductivityAsync(string userId, int month, int year);
    Task<List<Productivity>> GetTeamPendingAsync(string managerId);
    Task<List<Productivity>> GetByProjectAsync(int projectId);
    Task<Productivity> RegisterAsync(string userId, int projectId, DateTime date, decimal hours, string? description);
    Task<bool> ApproveAsync(int id, string managerId);
    Task<bool> RejectAsync(int id, string managerId, string reason);
    Task<decimal> GetProjectCostAsync(int projectId);
    Task<bool> HasEntryForDateAsync(string userId, int projectId, DateTime date);
}
