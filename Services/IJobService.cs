using TotalERP.Models;

namespace TotalERP.Services;

public interface IJobService
{
    Task<List<Job>> GetAllAsync();
    Task<Job?> GetByIdAsync(int id);
    Task<Job> CreateAsync(Job job);
    Task<Job> UpdateAsync(Job job);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
