using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TotalERP.Enums;
using TotalERP.Models;
using TotalERP.Services;

namespace TotalERP.Controllers;

[Authorize]
public class ProjectsController(
    IProjectService projectService,
    IDepartmentService deptService,
    IProductivityService productivityService,
    IPaymentPermissionService paymentService,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Projects";
        return View(await projectService.GetAllAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var project = await projectService.GetByIdAsync(id);
        if (project is null) return NotFound();
        ViewBag.TotalCost   = await projectService.GetTotalCostAsync(id);
        ViewBag.Productivities = await productivityService.GetByProjectAsync(id);
        ViewBag.Payments    = await paymentService.GetByProjectAsync(id);
        ViewData["Title"] = project.Name;
        return View(project);
    }

    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create()
    {
        await PopulateDepartmentsAsync();
        ViewData["Title"] = "Create Project";
        return View(new Project { StartDate = DateTime.Today, Status = ProjectStatus.Active });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(Project project)
    {
        ModelState.Remove(nameof(Project.Department));
        ModelState.Remove(nameof(Project.CreatedBy));
        if (!ModelState.IsValid) { await PopulateDepartmentsAsync(); ViewData["Title"] = "Create Project"; return View(project); }

        project.CreatedById = userManager.GetUserId(User)!;
        project.CreatedAt   = DateTime.UtcNow;
        await projectService.CreateAsync(project);
        TempData["Success"] = "Project created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int id)
    {
        var project = await projectService.GetByIdAsync(id);
        if (project is null) return NotFound();
        await PopulateDepartmentsAsync(project.DepartmentId);
        ViewData["Title"] = "Edit Project";
        return View(project);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int id, Project project)
    {
        if (id != project.Id) return BadRequest();
        ModelState.Remove(nameof(Project.Department));
        ModelState.Remove(nameof(Project.CreatedBy));
        if (!ModelState.IsValid) { await PopulateDepartmentsAsync(project.DepartmentId); ViewData["Title"] = "Edit Project"; return View(project); }

        var existing = await projectService.GetByIdAsync(id);
        if (existing is null) return NotFound();
        existing.Name         = project.Name;
        existing.Description  = project.Description;
        existing.DepartmentId = project.DepartmentId;
        existing.StartDate    = project.StartDate;
        existing.EndDate      = project.EndDate;
        existing.Status       = project.Status;
        existing.Budget       = project.Budget;
        await projectService.UpdateAsync(existing);
        TempData["Success"] = "Project updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDepartmentsAsync(int? selectedId = null)
    {
        ViewBag.Departments = new SelectList(await deptService.GetAllAsync(), "Id", "Name", selectedId);
        ViewBag.Statuses    = new SelectList(Enum.GetValues<ProjectStatus>().Select(s => new { Value = (int)s, Text = s.ToString() }), "Value", "Text");
    }
}
