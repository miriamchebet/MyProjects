using EMS.Data;
using EMS.Services;

namespace EMS.Data.Extensions
{
    public static class DbContextAuditExtensions
    {
        public static async Task<int> SaveWithAuditAsync(this ApplicationDbContext context, IAuditService auditService)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            // Log the entity changes BEFORE save
            await auditService.LogEntityChangesAsync(context);

            // Save the changes
            var result = await context.SaveChangesAsync();

            // Commit the audit + data together
            await transaction.CommitAsync();

            return result;
        }
    }
}
