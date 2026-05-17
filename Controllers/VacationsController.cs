using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TotalERP.Enums;
using TotalERP.Services;

namespace TotalERP.Controllers;

[Authorize]
public class VacationsController(
    IVacationService vacationService,
    IUserService userService,
    UserManager<ApplicationUser> userManager) : Controller
{
    // Employee: my vacation requests
    public async Task<IActionResult> My()
    {
        var userId = userManager.GetUserId(User)!;
        var balance = await vacationService.EnsureBalanceAsync(userId, DateTime.Today.Year);
        var requests = await vacationService.GetMyRequestsAsync(userId);
        ViewBag.Balance = balance;
        ViewData["Title"] = "My Vacations";
        return View(requests);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public new async Task<IActionResult> Request(VacationType type, DateTime startDate, DateTime endDate, string? reason)
    {
        var userId = userManager.GetUserId(User)!;
        var (success, error) = await vacationService.RequestAsync(userId, type, startDate, endDate, reason);
        TempData[success ? "Success" : "Error"] = success ? "Vacation request submitted." : error;
        return RedirectToAction(nameof(My));
    }

    // Manager: approve / reject
    [Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Approvals()
    {
        var userId = userManager.GetUserId(User)!;
        var requests = await vacationService.GetTeamPendingAsync(userId);
        ViewData["Title"] = "Vacation Approvals";
        return View(requests);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = userManager.GetUserId(User)!;
        await vacationService.ApproveAsync(id, userId);
        TempData["Success"] = "Vacation request approved.";
        return RedirectToAction(nameof(Approvals));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Reject(int id, string note)
    {
        var userId = userManager.GetUserId(User)!;
        await vacationService.RejectAsync(id, userId, note);
        TempData["Success"] = "Vacation request rejected.";
        return RedirectToAction(nameof(Approvals));
    }

    // Admin: manage balances
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Balances(int year = 0)
    {
        if (year == 0) year = DateTime.Today.Year;
        var balances = await vacationService.GetAllBalancesAsync(year);
        var allUsers = await userService.GetAllAsync();
        ViewBag.AllUsers = allUsers.Where(u => u.IsActive).ToList();
        ViewBag.Year = year;
        ViewData["Title"] = "Vacation Balances";
        return View(balances);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> SetBalance(string userId, int year, decimal annual, decimal casual, decimal sick)
    {
        await vacationService.SetBalanceAsync(userId, year, annual, casual, sick);
        TempData["Success"] = "Vacation balance updated.";
        return RedirectToAction(nameof(Balances), new { year });
    }
}
