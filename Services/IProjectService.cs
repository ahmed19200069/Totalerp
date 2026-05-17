using TotalERP.Enums;
using TotalERP.Models;

namespace TotalERP.Services;

public interface IProjectService
{
    Task<List<Project>> GetAllAsync();
    Task<List<Project>> GetByDepartmentAsync(int departmentId);
    Task<Project?> GetByIdAsync(int id);
    Task<Project> CreateAsync(Project project);
    Task<Project> UpdateAsync(Project project);
    Task DeleteAsync(int id);
    Task<decimal> GetTotalCostAsync(int projectId);
}
