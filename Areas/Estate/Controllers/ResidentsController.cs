using EMS.Data;
using EMS.Data.Extensions;
using EMS.Helpers;
using EMS.Models;
using EMS.Models.Accounts;
using EMS.Models.Admin;
using EMS.Models.Estate;
using EMS.Models.ViewModels;
using EMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    public class ResidentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly IAuditService _auditService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ResidentsController(
            ApplicationDbContext context,
            IUserService userService,
            IAuditService auditService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userService = userService;
            _auditService = auditService;
            _userManager = userManager;
        }

        // ===========================
        // INDEX - LIST UNITS & RESIDENTS
        // ===========================
        [Authorize(Roles = "Admin,Manager,Resident")]
        public async Task<IActionResult> Index(int? blockId, int? unitId)
        {
            var userId = _userManager.GetUserId(User);

            IQueryable<HouseUnit> unitsQuery = _context.Units
                .Include(u => u.Blocks)
                .Include(u => u.Residents)
                .AsQueryable();

            string title = "All Units";

            if (User.IsInRole("Resident"))
            {
                var loggedResident = await _context.Residents
                    .FirstOrDefaultAsync(r => r.CreatedBy == userId);

                if (loggedResident != null)
                {
                    unitId = loggedResident.HouseUnitId;
                    blockId = null;
                }
            }

            if (blockId.HasValue)
            {
                unitsQuery = unitsQuery.Where(u => u.BlockId == blockId);
                title = await _context.Blocks
                    .Where(b => b.Id == blockId)
                    .Select(b => b.Name)
                    .FirstOrDefaultAsync();
            }
            else if (unitId.HasValue)
            {
                unitsQuery = unitsQuery.Where(u => u.Id == unitId);
                var unitName = await _context.Units
                    .Where(u => u.Id == unitId)
                    .Select(u => u.UnitNumber)
                    .FirstOrDefaultAsync();
                title = $"Residents in Unit: {unitName}";
            }

            ViewBag.FilterBlockId = blockId;
            ViewBag.FilterUnitId = unitId;
            ViewBag.FilterTitle = title;

            var units = await unitsQuery.ToListAsync();
            return View(units);
        }

        // ===========================
        // UNIT RESIDENTS
        // ===========================
        [Authorize(Roles = "Admin,Manager,Resident")]
        public async Task<IActionResult> UnitResidents(int id)
        {
            var userId = _userManager.GetUserId(User);

            var unit = await _context.Units
                .Include(u => u.Residents)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (unit == null)
                return NotFound();

            if (User.IsInRole("Resident"))
            {
                var loggedResident = await _context.Residents
                    .FirstOrDefaultAsync(r => r.CreatedBy == userId);

                if (loggedResident == null)
                    return Unauthorized();

                // Principal sees all, others see only self
                var filteredResidents = loggedResident.IsPrincipal
                    ? unit.Residents.ToList()
                    : unit.Residents.Where(r => r.Id == loggedResident.Id).ToList();

                unit.Residents = filteredResidents;
            }

            return View(unit);
        }

        // ===========================
        // DETAILS (RESIDENT PROFILE)
        // ===========================
        [HttpGet]
        [Authorize(Roles = "Resident,Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
                return NotFound("Resident ID is required.");

            var userId = _userManager.GetUserId(User);
            Resident resident = null;

            if (User.IsInRole("Admin"))
            {
                resident = await _context.Residents
                    .Include(r => r.HouseUnit)
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.Id == id.Value);
            }
            else
            {
                var loggedResident = await _context.Residents
                    .FirstOrDefaultAsync(r => r.CreatedBy == userId);

                if (loggedResident == null)
                    return Unauthorized();

                resident = await _context.Residents
                    .Include(r => r.HouseUnit)
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.Id == id.Value && r.HouseUnitId == loggedResident.HouseUnitId);

                if (resident == null)
                    return Unauthorized("You cannot view this resident.");
            }

            if (resident == null)
                return NotFound("Resident record not found.");

            // Only principal sees utilities
            var utilities = resident.IsPrincipal
                ? await _context.UtilityCharges
                    .Where(u => u.HouseUnitId == resident.HouseUnitId)
                    .OrderByDescending(u => u.BillingDate)
                    .ToListAsync()
                : new List<UtilityCharge>();

            var payments = resident.IsPrincipal
                ? await _context.Payments
                    .Include(p => p.Invoice)
                    .Where(p => p.Invoice.HouseUnitId == resident.HouseUnitId)
                    .OrderByDescending(p => p.PaymentDate)
                    .ToListAsync()
                : new List<Payment>();

            ViewBag.Utilities = utilities;
            ViewBag.Payment = payments;
            ViewBag.IsPrincipal = resident.IsPrincipal;

            return View(resident);
        }

        // ===========================
        // CREATE RESIDENT
        // ===========================
        public IActionResult Create(int? houseUnitId)
        {
            if (!houseUnitId.HasValue ||
                !_context.Units.Any(u => u.Id == houseUnitId.Value))
            {
                this.SetAlert("Invalid Unit reference.", AlertType.Danger);
                return RedirectToAction("Index", "Units");
            }

            ViewData["Relationships"] = EnumHelper.ToSelectList<Relationship>();
            return View(new Resident { HouseUnitId = houseUnitId.Value });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Resident resident)
        {
            resident.CreatedBy = _userService.GetCurrentUserId();

            if (!ModelState.IsValid)
            {
                ViewData["Relationships"] = EnumHelper.ToSelectList<Relationship>();
                return View(resident);
            }

            // Principal requirement
            if (!resident.IsPrincipal)
            {
                bool hasPrincipal = _context.Residents
                    .Any(r => r.HouseUnitId == resident.HouseUnitId && r.IsPrincipal);

                if (!hasPrincipal)
                {
                    this.SetAlert("A Principal Resident must be added first.", AlertType.Danger);
                    return View(resident);
                }
            }

            _context.Add(resident);
            await _context.SaveWithAuditAsync(_auditService);

            return RedirectToAction(nameof(Index), new { unitId = resident.HouseUnitId });
        }

        // ===========================
        // EDIT RESIDENT
        // ===========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var resident = await _context.Residents.FindAsync(id);
            if (resident == null) return NotFound();

            ViewData["Relationships"] = EnumHelper.ToSelectList<Relationship>();
            return View(resident);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Resident resident)
        {
            if (id != resident.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["Relationships"] = EnumHelper.ToSelectList<Relationship>();
                return View(resident);
            }

            _context.Update(resident);
            await _context.SaveWithAuditAsync(_auditService);

            return RedirectToAction(nameof(Index), new { unitId = resident.HouseUnitId });
        }

        // ===========================
        // DELETE RESIDENT
        // ===========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var resident = await _context.Residents
                .Include(r => r.User)
                .Include(r => r.HouseUnit)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (resident == null) return NotFound();

            return View(resident);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resident = await _context.Residents.FindAsync(id);

            if (resident != null)
            {
                _context.Residents.Remove(resident);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ===========================
        // MY PROFILE
        // ===========================
        [Authorize(Roles = "Resident")]
        public async Task<IActionResult> MyProfile()
        {
            var userId = _userManager.GetUserId(User);

            var resident = await _context.Residents
                .Include(r => r.User)
                .Include(r => r.HouseUnit)
                .FirstOrDefaultAsync(r => r.CreatedBy == userId);

            if (resident == null)
            {
                TempData["Error"] = "Resident profile not found. Please contact the administrator.";
                return RedirectToAction("Login", "Account", new { area = "Admin" });
            }

            var otherResidents = await _context.Residents
                .Include(r => r.User)
                .Where(r => r.HouseUnitId == resident.HouseUnitId && r.Id != resident.Id)
                .ToListAsync();

            if (!resident.IsPrincipal)
                otherResidents.Clear(); // Non-principal sees only self

            var utilities = resident.IsPrincipal
                ? await _context.UtilityCharges
                    .Where(u => u.HouseUnitId == resident.HouseUnitId)
                    .OrderByDescending(u => u.BillingDate)
                    .ToListAsync()
                : new List<UtilityCharge>();

            var payments = resident.IsPrincipal
                ? await _context.Payments
                    .Include(p => p.Invoice)
                    .Where(p => p.Invoice.HouseUnitId == resident.HouseUnitId)
                    .OrderByDescending(p => p.PaymentDate)
                    .ToListAsync()
                : new List<Payment>();

            var viewModel = new MyProfileViewModel
            {
                Resident = resident,
                OtherResidents = otherResidents,
                Utilities = utilities,
                Payments = payments
            };

            return View(viewModel);
        }

        // ===========================
        // DASHBOARD
        // ===========================
        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);

            var resident = await _context.Residents
                .Include(r => r.HouseUnit)
                    .ThenInclude(u => u.Blocks)
                .FirstOrDefaultAsync(r => r.CreatedBy == userId);

            if (resident == null)
                return NotFound("Resident not found.");

            var unitId = resident.HouseUnitId;

            var invoices = await _context.Invoices
                .Where(i => i.HouseUnitId == unitId && (i.IsPaid == false || i.IsPaid == null))
                .ToListAsync();

            var visitors = await _context.Visits
                .Where(v => v.HouseUnitId == unitId)
                .OrderByDescending(v => v.TimeIn)
                .Take(3)
                .ToListAsync();

            var notifications = await _context.Notifications
                .Where(n => n.HouseUnitId == unitId)
                .OrderByDescending(n => n.SentOn)
                .Take(5)
                .ToListAsync();

            var model = new
            {
                Resident = resident,
                HouseUnit = resident.HouseUnit,
                Block = resident.HouseUnit?.Blocks,
                PendingInvoices = invoices,
                RecentVisitors = visitors,
                Notifications = notifications
            };

            return View(model);
        }
    }
}
