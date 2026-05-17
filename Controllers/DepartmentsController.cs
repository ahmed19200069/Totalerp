using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TotalERP.Models;
using TotalERP.Services;

namespace TotalERP.Controllers;

[Authorize(Policy = "AdminOnly")]
public class DepartmentsController(IDepartmentService deptService, IUserService userService) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Departments";
        return View(await deptService.GetAllAsync());
    }

    public async Task<IActionResult> Create()
    {
        await PopulateManagersAsync();
        ViewData["Title"] = "Create Department";
        return View(new Department());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department dept)
    {
        if (!ModelState.IsValid) { await PopulateManagersAsync(); ViewData["Title"] = "Create Department"; return View(dept); }
        await deptService.CreateAsync(dept);
        TempData["Success"] = "Department created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var dept = await deptService.GetByIdAsync(id);
        if (dept is null) return NotFound();
        await PopulateManagersAsync(dept.ManagerId);
        ViewData["Title"] = "Edit Department";
        return View(dept);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department dept)
    {
        if (id != dept.Id) return BadRequest();
        if (!ModelState.IsValid) { await PopulateManagersAsync(dept.ManagerId); ViewData["Title"] = "Edit Department"; return View(dept); }
        await deptService.UpdateAsync(dept);
        TempData["Success"] = "Department updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await deptService.DeleteAsync(id);
        TempData["Success"] = "Department deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateManagersAsync(string? selectedId = null)
    {
        var managers = await userService.GetAllAsync();
        ViewBag.Managers = new SelectList(managers.Where(u => u.IsActive), "Id", "FullName", selectedId);
    }
}
