using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TotalERP.Models;
using TotalERP.Services;

namespace TotalERP.Controllers;

[Authorize(Policy = "AdminOnly")]
public class UsersController(
    IUserService userService,
    IJobService jobService,
    IDepartmentService deptService) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Employees";
        return View(await userService.GetAllAsync());
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        ViewData["Title"] = "Create Employee";
        return View(new ApplicationUser { HireDate = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ApplicationUser user, string password, string role)
    {
        // Remove Identity internals that are not part of the form
        foreach (var key in new[] {
            nameof(ApplicationUser.PasswordHash), nameof(ApplicationUser.UserName),
            nameof(ApplicationUser.NormalizedUserName), nameof(ApplicationUser.NormalizedEmail),
            nameof(ApplicationUser.SecurityStamp), nameof(ApplicationUser.ConcurrencyStamp),
            nameof(ApplicationUser.LockoutEnd), nameof(ApplicationUser.PhoneNumber)
        }) ModelState.Remove(key);

        if (!ModelState.IsValid) { await PopulateDropdownsAsync(); ViewData["Title"] = "Create Employee"; return View(user); }

        // Set required Identity fields
        user.UserName       = user.Email;
        user.EmailConfirmed = true;

        var result = await userService.CreateAsync(user, password, role);
        if (result.Succeeded)
        {
            TempData["Success"] = "Employee created successfully.";
            return RedirectToAction(nameof(Index));
        }
        foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
        await PopulateDropdownsAsync();
        ViewData["Title"] = "Create Employee";
        return View(user);
    }

    public async Task<IActionResult> Edit(string id)
    {
        var user = await userService.GetByIdAsync(id);
        if (user is null) return NotFound();
        await PopulateDropdownsAsync(user.ManagerId, user.JobId, user.DepartmentId);
        ViewBag.CurrentRole = await userService.GetRoleAsync(user);
        ViewData["Title"] = "Edit Employee";
        return View(user);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, ApplicationUser user, string role)
    {
        if (id != user.Id) return BadRequest();
        ModelState.Remove(nameof(ApplicationUser.PasswordHash));
        if (!ModelState.IsValid) { await PopulateDropdownsAsync(user.ManagerId, user.JobId, user.DepartmentId); ViewData["Title"] = "Edit Employee"; return View(user); }

        var existing = await userService.GetByIdAsync(id);
        if (existing is null) return NotFound();

        existing.FirstName    = user.FirstName;
        existing.LastName     = user.LastName;
        existing.Email        = user.Email;
        existing.UserName     = user.Email;
        existing.JobId        = user.JobId;
        existing.DepartmentId = user.DepartmentId;
        existing.ManagerId    = user.ManagerId;
        existing.HourlyRate   = user.HourlyRate;
        existing.HireDate     = user.HireDate;
        existing.IsActive     = user.IsActive;

        await userService.UpdateAsync(existing);
        await userService.ChangeRoleAsync(id, role);
        TempData["Success"] = "Employee updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id)
    {
        await userService.DeactivateAsync(id);
        TempData["Success"] = "Employee deactivated.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(string? managerId = null, int? jobId = null, int? deptId = null)
    {
        var users = await userService.GetAllAsync();
        ViewBag.Managers    = new SelectList(users.Where(u => u.IsActive), "Id", "FullName", managerId);
        ViewBag.Jobs        = new SelectList(await jobService.GetAllAsync(), "Id", "Name", jobId);
        ViewBag.Departments = new SelectList(await deptService.GetAllAsync(), "Id", "Name", deptId);
        ViewBag.Roles       = new SelectList(await userService.GetRolesAsync());
    }
}
