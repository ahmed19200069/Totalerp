using Microsoft.EntityFrameworkCore;
using TotalERP.Data;
using TotalERP.Enums;
using TotalERP.Models;

namespace TotalERP.Services;

public class ProjectService(ApplicationDbContext db) : IProjectService
{
    public Task<List<Project>> GetAllAsync() =>
        db.Projects
            .Include(p => p.Department)
            .Include(p => p.CreatedBy)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public Task<List<Project>> GetByDepartmentAsync(int departmentId) =>
        db.Projects
            .Include(p => p.Department)
            .Where(p => p.DepartmentId == departmentId)
            .ToListAsync();

    public Task<Project?> GetByIdAsync(int id) =>
        db.Projects
            .Include(p => p.Department)
            .Include(p => p.CreatedBy)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Project> CreateAsync(Project project)
    {
        db.Projects.Add(project);
        await db.SaveChangesAsync();
        return project;
    }

    public async Task<Project> UpdateAsync(Project project)
    {
        db.Projects.Update(project);
        await db.SaveChangesAsync();
        return project;
    }

    public async Task DeleteAsync(int id)
    {
        var project = await db.Projects.FindAsync(id);
        if (project is not null)
        {
            db.Projects.Remove(project);
            await db.SaveChangesAsync();
        }
    }

    public Task<decimal> GetTotalCostAsync(int projectId) =>
        db.Productivities
            .Where(p => p.ProjectId == projectId && p.Status == RequestStatus.Approved)
            .SumAsync(p => p.Cost);
}
