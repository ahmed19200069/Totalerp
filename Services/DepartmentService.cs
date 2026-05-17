using Microsoft.EntityFrameworkCore;
using TotalERP.Data;
using TotalERP.Models;

namespace TotalERP.Services;

public class DepartmentService(ApplicationDbContext db) : IDepartmentService
{
    public Task<List<Department>> GetAllAsync() =>
        db.Departments
            .Include(d => d.Manager)
            .OrderBy(d => d.Name)
            .ToListAsync();

    public Task<Department?> GetByIdAsync(int id) =>
        db.Departments
            .Include(d => d.Manager)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<Department> CreateAsync(Department department)
    {
        db.Departments.Add(department);
        await db.SaveChangesAsync();
        return department;
    }

    public async Task<Department> UpdateAsync(Department department)
    {
        db.Departments.Update(department);
        await db.SaveChangesAsync();
        return department;
    }

    public async Task DeleteAsync(int id)
    {
        var dept = await db.Departments.FindAsync(id);
        if (dept is not null)
        {
            db.Departments.Remove(dept);
            await db.SaveChangesAsync();
        }
    }
}
