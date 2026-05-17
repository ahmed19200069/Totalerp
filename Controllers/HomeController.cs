using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TotalERP.Data;
using TotalERP.Enums;

namespace TotalERP.Controllers;

[Authorize]
public class HomeController(ApplicationDbContext db, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;

        ViewBag.TotalProjects    = await db.Projects.CountAsync(p => p.Status == ProjectStatus.Active);
        ViewBag.PendingProductivity = await db.Productivities.CountAsync(p => p.Status == RequestStatus.Pending);
        ViewBag.PendingVacations = await db.VacationRequests.CountAsync(v => v.Status == RequestStatus.Pending);
        ViewBag.TotalEmployees   = await db.Users.CountAsync(u => u.IsActive);
        ViewBag.PendingPayments  = await db.PaymentPermissions.CountAsync(p => p.Status == RequestStatus.Pending);

        // Recent productivity for current user
        ViewBag.MyRecentProductivity = await db.Productivities
            .Include(p => p.Project)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Date)
            .Take(5)
            .ToListAsync();

        ViewData["Title"] = "Dashboard";
        return View();
    }
}
