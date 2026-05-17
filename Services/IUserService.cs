using Microsoft.AspNetCore.Identity;

namespace TotalERP.Services;

public interface IUserService
{
    Task<List<ApplicationUser>> GetAllAsync();
    Task<ApplicationUser?> GetByIdAsync(string id);
    Task<List<ApplicationUser>> GetByManagerAsync(string managerId);
    Task<List<ApplicationUser>> GetByDepartmentAsync(int departmentId);
    Task<IdentityResult> CreateAsync(ApplicationUser user, string password, string role);
    Task<IdentityResult> UpdateAsync(ApplicationUser user);
    Task<IdentityResult> ChangeRoleAsync(string userId, string newRole);
    Task<IdentityResult> DeactivateAsync(string userId);
    Task<string> GetRoleAsync(ApplicationUser user);
    Task<List<string>> GetRolesAsync();
}
