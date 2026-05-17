using Microsoft.EntityFrameworkCore;
using TotalERP.Data;
using TotalERP.Models;

namespace TotalERP.Services;

public class JobService(ApplicationDbContext db) : IJobService
{
    public Task<List<Job>> GetAllAsync() =>
        db.Jobs.OrderBy(j => j.Name).ToListAsync();

    public Task<Job?> GetByIdAsync(int id) =>
        db.Jobs.FindAsync(id).AsTask();

    public async Task<Job> CreateAsync(Job job)
    {
        db.Jobs.Add(job);
        await db.SaveChangesAsync();
        return job;
    }

    public async Task<Job> UpdateAsync(Job job)
    {
        db.Jobs.Update(job);
        await db.SaveChangesAsync();
        return job;
    }

    public async Task DeleteAsync(int id)
    {
        var job = await db.Jobs.FindAsync(id);
        if (job is not null)
        {
            db.Jobs.Remove(job);
            await db.SaveChangesAsync();
        }
    }

    public Task<bool> ExistsAsync(int id) =>
        db.Jobs.AnyAsync(j => j.Id == id);
}
