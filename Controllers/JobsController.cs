using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TotalERP.Models;
using TotalERP.Services;

namespace TotalERP.Controllers;

[Authorize(Policy = "AdminOnly")]
public class JobsController(IJobService jobService) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Jobs";
        return View(await jobService.GetAllAsync());
    }

    public IActionResult Create()
    {
        ViewData["Title"] = "Create Job";
        return View(new Job());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Job job)
    {
        if (!ModelState.IsValid) { ViewData["Title"] = "Create Job"; return View(job); }
        await jobService.CreateAsync(job);
        TempData["Success"] = "Job created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var job = await jobService.GetByIdAsync(id);
        if (job is null) return NotFound();
        ViewData["Title"] = "Edit Job";
        return View(job);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Job job)
    {
        if (id != job.Id) return BadRequest();
        if (!ModelState.IsValid) { ViewData["Title"] = "Edit Job"; return View(job); }
        await jobService.UpdateAsync(job);
        TempData["Success"] = "Job updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await jobService.DeleteAsync(id);
        TempData["Success"] = "Job deleted.";
        return RedirectToAction(nameof(Index));
    }
}
