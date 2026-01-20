using EMS.Data;
using EMS.Models.Admin;
using EMS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Security.Claims;
using System.Text.Json;

namespace EMS.Services
{
    public class AuditService : IAuditService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserService _userService;

        public AuditService(IHttpContextAccessor httpContextAccessor, IUserService userService, ApplicationDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _userService = userService;
            _context = context;
        }

        public async Task LogAsync(string actionType, string tableName, string recordId, string changes)
        {
            var user = await _userService.GetCurrentUserAsync();

            var log = new AuditLog
            {
                UserId = user?.Id,
                UserName = user?.UserName,
                ActionType = actionType,
                TableName = tableName,
                RecordId = recordId,
                Changes = changes,
                Timestamp = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public Task LogAsync(string v1, string v2)
        {
            throw new NotImplementedException();
        }

        public Task LogAsync(string v1, string v2, string? name)
        {
            throw new NotImplementedException();
        }

        public async Task LogEntityChangesAsync(ApplicationDbContext context)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = user?.Identity?.Name;

            var logs = context.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified || e.State == EntityState.Added || e.State == EntityState.Deleted)
                .Select(entry => CreateAuditLog(entry, userId, userName))
                .Where(log => log != null)
                .ToList();

            context.Set<AuditLog>().AddRange(logs);
            await context.SaveChangesAsync();
        }

        private AuditLog CreateAuditLog(EntityEntry entry, string userId, string userName)
        {
            string action = entry.State.ToString();
            string tableName = entry.Entity.GetType().Name;
            string recordId = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString();

            var changes = entry.Properties
                .Where(p => entry.State == EntityState.Added ||
                            entry.State == EntityState.Deleted ||
                            (entry.State == EntityState.Modified && !Equals(p.OriginalValue, p.CurrentValue)))
                .ToDictionary(
                    p => p.Metadata.Name,
                    p => new
                    {
                        Original = entry.State == EntityState.Added ? null : p.OriginalValue,
                        Current = entry.State == EntityState.Deleted ? null : p.CurrentValue
                    });

            return new AuditLog
            {
                UserId = userId,
                UserName = userName,
                ActionType = action,
                TableName = tableName,
                RecordId = recordId,
                Changes = JsonSerializer.Serialize(changes),
                Timestamp = DateTime.UtcNow
            };
        }
    }

}
