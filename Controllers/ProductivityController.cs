using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TotalERP.Services;

namespace TotalERP.Controllers;

[Authorize]
public class ProductivityController(
    IProductivityService productivityService,
    IProjectService projectService,
    UserManager<ApplicationUser> userManager) : Controller
{
    // Employee: view & register own daily productivity
    public async Task<IActionResult> My(int month = 0, int year = 0)
    {
        if (month == 0) month = DateTime.Today.Month;
        if (year  == 0) year  = DateTime.Today.Year;

        var userId = userManager.GetUserId(User)!;
        var entries = await productivityService.GetMyProductivityAsync(userId, month, year);
        var projects = await projectService.GetAllAsync();

        ViewBag.Projects  = new SelectList(projects.Where(p => p.Status == Enums.ProjectStatus.Active), "Id", "Name");
        ViewBag.Month     = month;
        ViewBag.Year      = year;
        ViewBag.TotalHours = entries.Sum(e => e.Hours);
        ViewBag.TotalCost  = entries.Sum(e => e.Cost);
        ViewData["Title"] = "My Productivity";
        return View(entries);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(int projectId, DateTime date, decimal hours, string? description)
    {
        var userId = userManager.GetUserId(User)!;
        if (hours <= 0 || hours > 24)
        {
            TempData["Error"] = "Hours must be between 0.1 and 24.";
            return RedirectToAction(nameof(My));
        }
        if (await productivityService.HasEntryForDateAsync(userId, projectId, date))
        {
            TempData["Error"] = "You already have an entry for this project on this date.";
            return RedirectToAction(nameof(My));
        }
        await productivityService.RegisterAsync(userId, projectId, date, hours, description);
        TempData["Success"] = "Productivity entry registered and pending approval.";
        return RedirectToAction(nameof(My));
    }

    // Manager: approve / reject team entries
    [Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Approvals()
    {
        var userId = userManager.GetUserId(User)!;
        var entries = await productivityService.GetTeamPendingAsync(userId);
        ViewData["Title"] = "Productivity Approvals";
        return View(entries);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = userManager.GetUserId(User)!;
        await productivityService.ApproveAsync(id, userId);
        TempData["Success"] = "Entry approved.";
        return RedirectToAction(nameof(Approvals));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Reject(int id, string reason)
    {
        var userId = userManager.GetUserId(User)!;
        await productivityService.RejectAsync(id, userId, reason);
        TempData["Success"] = "Entry rejected.";
        return RedirectToAction(nameof(Approvals));
    }
}
