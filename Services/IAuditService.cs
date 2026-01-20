using EMS.Data;

namespace EMS.Services
{
    public interface IAuditService
    {
        Task LogAsync(string actionType, string tableName, string recordId, string changes);
        Task LogAsync(string v1, string v2);
        Task LogAsync(string v1, string v2, string? name);
        Task LogEntityChangesAsync(ApplicationDbContext context);
    }
}
