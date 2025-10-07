using EMS.Data;

namespace EMS.Services
{
    public interface IAuditService
    {
        Task LogAsync(string actionType, string tableName, string recordId, string changes);
        Task LogEntityChangesAsync(ApplicationDbContext context);
    }
}
