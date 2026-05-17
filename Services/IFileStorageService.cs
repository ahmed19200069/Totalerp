using TotalERP.Models;

namespace TotalERP.Services;

public interface IFileStorageService
{
    Task<Attachment> SaveFileAsync(IFormFile file, string entityType, int entityId, string uploadedById);
    Task DeleteFileAsync(Attachment attachment);
    string GetFileUrl(Attachment attachment);
    Task<List<Attachment>> GetAttachmentsAsync(string entityType, int entityId);
    Task DeleteAttachmentAsync(int attachmentId);
}
