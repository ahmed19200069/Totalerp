using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TotalERP.Data;

namespace TotalERP.Services;

public class UserService(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : IUserService
{
    public Task<List<ApplicationUser>> GetAllAsync() =>
        db.Users
            .Include(u => u.Job)
            .Include(u => u.Department)
            .Include(u => u.Manager)
            .OrderBy(u => u.FirstName)
            .ToListAsync();

    public Task<ApplicationUser?> GetByIdAsync(string id) =>
        db.Users
            .Include(u => u.Job)
            .Include(u => u.Department)
            .Include(u => u.Manager)
            .FirstOrDefaultAsync(u => u.Id == id);

    public Task<List<ApplicationUser>> GetByManagerAsync(string managerId) =>
        db.Users
            .Include(u => u.Department)
            .Where(u => u.ManagerId == managerId && u.IsActive)
            .ToListAsync();

    public Task<List<ApplicationUser>> GetByDepartmentAsync(int departmentId) =>
        db.Users
            .Where(u => u.DepartmentId == departmentId && u.IsActive)
            .ToListAsync();

    public async Task<IdentityResult> CreateAsync(ApplicationUser user, string password, string role)
    {
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
        return result;
    }

    public Task<IdentityResult> UpdateAsync(ApplicationUser user) =>
        userManager.UpdateAsync(user);

    public async Task<IdentityResult> ChangeRoleAsync(string userId, string newRole)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return IdentityResult.Failed(new IdentityError { Description = "User not found" });

        var currentRoles = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, currentRoles);
        return await userManager.AddToRoleAsync(user, newRole);
    }

    public async Task<IdentityResult> DeactivateAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return IdentityResult.Failed(new IdentityError { Description = "User not found" });
        user.IsActive = false;
        return await userManager.UpdateAsync(user);
    }

    public async Task<string> GetRoleAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return roles.FirstOrDefault() ?? "Employee";
    }

    public Task<List<string>> GetRolesAsync() =>
        roleManager.Roles.Select(r => r.Name!).ToListAsync();
}
