using Microsoft.EntityFrameworkCore;
using TotalERP.Data;
using TotalERP.Models;

namespace TotalERP.Services;

public class FileStorageService(ApplicationDbContext db, IWebHostEnvironment env) : IFileStorageService
{
    private static readonly string[] AllowedExtensions = [".pdf", ".png", ".jpg", ".jpeg", ".docx", ".xlsx"];
    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

    public async Task<Attachment> SaveFileAsync(IFormFile file, string entityType, int entityId, string uploadedById)
    {
        if (file.Length > MaxFileSize)
            throw new InvalidOperationException("File size exceeds the maximum allowed size of 10 MB.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException($"File type '{ext}' is not allowed. Allowed: pdf, png, jpg, docx, xlsx.");

        var storedName = $"{Guid.NewGuid()}{ext}";
        var relativePath = Path.Combine("uploads", entityType, entityId.ToString());
        var physicalDir = Path.Combine(env.WebRootPath, relativePath);
        Directory.CreateDirectory(physicalDir);

        var physicalPath = Path.Combine(physicalDir, storedName);
        await using var stream = new FileStream(physicalPath, FileMode.Create);
        await file.CopyToAsync(stream);

        var attachment = new Attachment
        {
            EntityType = entityType,
            EntityId = entityId,
            OriginalFileName = file.FileName,
            StoredFileName = storedName,
            FilePath = Path.Combine(relativePath, storedName).Replace('\\', '/'),
            FileSize = file.Length,
            MimeType = file.ContentType,
            UploadedById = uploadedById,
            UploadedAt = DateTime.UtcNow,
            PaymentPermissionId = entityType == "PaymentPermission" ? entityId : null
        };

        db.Attachments.Add(attachment);
        await db.SaveChangesAsync();
        return attachment;
    }

    public async Task DeleteFileAsync(Attachment attachment)
    {
        var physicalPath = Path.Combine(env.WebRootPath, attachment.FilePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(physicalPath))
            File.Delete(physicalPath);

        db.Attachments.Remove(attachment);
        await db.SaveChangesAsync();
    }

    public string GetFileUrl(Attachment attachment) => $"/{attachment.FilePath}";

    public Task<List<Attachment>> GetAttachmentsAsync(string entityType, int entityId) =>
        db.Attachments
            .Include(a => a.UploadedBy)
            .Where(a => a.EntityType == entityType && a.EntityId == entityId)
            .OrderByDescending(a => a.UploadedAt)
            .ToListAsync();

    public async Task DeleteAttachmentAsync(int attachmentId)
    {
        var attachment = await db.Attachments.FindAsync(attachmentId);
        if (attachment is not null)
            await DeleteFileAsync(attachment);
    }
}
