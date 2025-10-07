using System.Linq;
using System.Threading.Tasks;
using EMS.Data;
using EMS.Models.Admin;
using EMS.Services.Audit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EMS.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AuditLogsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuditLogsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string user, string actionType, string table, DateTime? date)
        {
            var logsQuery = _context.Set<AuditLog>().AsQueryable();

            if (!string.IsNullOrEmpty(user))
                logsQuery = logsQuery.Where(l => l.UserName.Contains(user));

            if (!string.IsNullOrEmpty(actionType))
                logsQuery = logsQuery.Where(l => l.ActionType == actionType);

            if (!string.IsNullOrEmpty(table))
                logsQuery = logsQuery.Where(l => l.TableName.Contains(table));

            if (date.HasValue)
                logsQuery = logsQuery.Where(l => l.Timestamp.Date == date.Value.Date);

            var logs = await logsQuery
                .OrderByDescending(l => l.Timestamp)
                .Take(200)
                .ToListAsync();

            ViewBag.Users = await _context.Set<AuditLog>().Select(l => l.UserName).Distinct().ToListAsync();
            ViewBag.Actions = new[] { "Added", "Modified", "Deleted" };
            ViewBag.Tables = await _context.Set<AuditLog>().Select(l => l.TableName).Distinct().ToListAsync();

            return View(logs);
        }


        public async Task<IActionResult> Details(int id)
        {
            var log = await _context.Set<AuditLog>().FindAsync(id);
            if (log == null)
                return NotFound();

            var changes = AuditLogParser.ParseChanges(log.Changes);
            var viewModel = new AuditLogViewModel
            {
                Log = log,
                Changes = changes
            };

            return View(viewModel);
        }
    }
}
