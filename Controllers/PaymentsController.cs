using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TotalERP.Enums;
using TotalERP.Models;
using TotalERP.Services;

namespace TotalERP.Controllers;

[Authorize]
public class PaymentsController(
    IPaymentPermissionService paymentService,
    IProjectService projectService,
    IFileStorageService fileService,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Payment Permissions - أذونات الدفع";
        return View(await paymentService.GetAllAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var pp = await paymentService.GetByIdAsync(id);
        if (pp is null) return NotFound();
        ViewData["Title"] = $"Permission {pp.PermissionNumber}";
        return View(pp);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateProjectsAsync();
        ViewData["Title"] = "New Payment Permission";
        return View(new PaymentPermission { Date = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PaymentPermission pp, List<IFormFile>? attachments)
    {
        ModelState.Remove(nameof(PaymentPermission.PermissionNumber));
        ModelState.Remove(nameof(PaymentPermission.Project));
        ModelState.Remove(nameof(PaymentPermission.CreatedBy));
        if (!ModelState.IsValid) { await PopulateProjectsAsync(); ViewData["Title"] = "New Payment Permission"; return View(pp); }

        pp.CreatedById = userManager.GetUserId(User)!;
        pp.Status = RequestStatus.Pending;
        await paymentService.CreateAsync(pp);

        // Upload any attached files immediately
        if (attachments is { Count: > 0 })
        {
            var userId = userManager.GetUserId(User)!;
            foreach (var file in attachments.Where(f => f.Length > 0))
            {
                try { await fileService.SaveFileAsync(file, "PaymentPermission", pp.Id, userId); }
                catch { /* individual file errors handled on Details page */ }
            }
        }

        TempData["Success"] = $"Payment permission {pp.PermissionNumber} created successfully.";
        return RedirectToAction(nameof(Details), new { id = pp.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadAttachment(int id, IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            TempData["Error"] = "Please select a file.";
            return RedirectToAction(nameof(Details), new { id });
        }
        var userId = userManager.GetUserId(User)!;
        try
        {
            await fileService.SaveFileAsync(file, "PaymentPermission", id, userId);
            TempData["Success"] = "File uploaded successfully.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAttachment(int attachmentId, int permissionId)
    {
        await fileService.DeleteAttachmentAsync(attachmentId);
        TempData["Success"] = "Attachment deleted.";
        return RedirectToAction(nameof(Details), new { id = permissionId });
    }

    [Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Approvals()
    {
        var all = await paymentService.GetAllAsync();
        ViewData["Title"] = "Payment Approvals";
        return View(all.Where(p => p.Status == RequestStatus.Pending).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = userManager.GetUserId(User)!;
        await paymentService.ApproveAsync(id, userId);
        TempData["Success"] = "Payment permission approved.";
        return RedirectToAction(nameof(Approvals));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "ManagerOrAdmin")]
    public async Task<IActionResult> Reject(int id, string reason)
    {
        var userId = userManager.GetUserId(User)!;
        await paymentService.RejectAsync(id, userId, reason);
        TempData["Success"] = "Payment permission rejected.";
        return RedirectToAction(nameof(Approvals));
    }

    private async Task PopulateProjectsAsync(int? selectedId = null)
    {
        var projects = await projectService.GetAllAsync();
        ViewBag.Projects = new SelectList(projects, "Id", "Name", selectedId);
        ViewBag.Types = new SelectList(Enum.GetValues<PaymentType>()
            .Select(t => new { Value = (int)t, Text = t == PaymentType.Expense ? "صرف (Expense)" : "قبض (Receipt)" }),
            "Value", "Text");
    }
}
