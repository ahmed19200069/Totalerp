using TotalERP.Enums;
using TotalERP.Models;

namespace TotalERP.Services;

public interface IPaymentPermissionService
{
    Task<List<PaymentPermission>> GetAllAsync();
    Task<List<PaymentPermission>> GetByProjectAsync(int projectId);
    Task<PaymentPermission?> GetByIdAsync(int id);
    Task<PaymentPermission> CreateAsync(PaymentPermission permission);
    Task<PaymentPermission> UpdateAsync(PaymentPermission permission);
    Task<bool> ApproveAsync(int id, string approverId);
    Task<bool> RejectAsync(int id, string approverId, string reason);
    Task DeleteAsync(int id);
    Task<string> GeneratePermissionNumberAsync();
}
