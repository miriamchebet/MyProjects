using EMS.Data;
using EMS.Models;
using EMS.Models.Accounts; // Invoice and Payment are here
using EMS.Models.Admin;
using EMS.Models.Estate;   // UtilityCharge, HouseUnit, Resident are here
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    [Authorize(Roles = "Admin,Resident")]
    public class UtilitiesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UtilitiesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ========================== ADMIN / RESIDENT LIST ==========================
        public async Task<IActionResult> Index(int? highlightId)
        {
            if (User.IsInRole("Admin"))
            {
                // Admin sees ALL unpaid utilities across all units
                var adminUtilities = await _context.UtilityCharges
                    .Include(u => u.HouseUnit)
                    .Where(u => !u.IsPaid)
                    .OrderByDescending(u => u.BillingDate)
                    .ToListAsync();

                var viewModel = new UtilitiesIndexViewModel
                {
                    AdminUtilities = adminUtilities,
                    HighlightId = highlightId
                };

                return View(viewModel);
            }

            // Resident sees only their unit's unpaid utilities
            var userId = _userManager.GetUserId(User);
            var resident = await _context.Residents
                .Include(r => r.HouseUnit)
                .FirstOrDefaultAsync(r => r.CreatedBy == userId);

            if (resident == null)
                return Unauthorized();

            var utilities = await _context.UtilityCharges
                .Where(u => u.HouseUnitId == resident.HouseUnitId && !u.IsPaid)
                .OrderByDescending(u => u.BillingDate)
                .ToListAsync();

            var residentViewModel = new UtilitiesIndexViewModel
            {
                AdminUtilities = utilities,
                HighlightId = highlightId
            };

            return View(residentViewModel);
        }

        // ========================== DETAILS ==========================
        [Authorize(Roles = "Admin,Resident")]
        public async Task<IActionResult> Details(int id)
        {
            var utility = await _context.UtilityCharges
                .Include(u => u.HouseUnit)
                .Include(u => u.Invoice)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (utility == null)
                return NotFound();

            // Check authorization for residents
            if (User.IsInRole("Resident"))
            {
                var userId = _userManager.GetUserId(User);
                var resident = await _context.Residents
                    .FirstOrDefaultAsync(r => r.CreatedBy == userId);

                if (resident == null || utility.HouseUnitId != resident.HouseUnitId)
                    return Unauthorized();
            }

            return View(utility);
        }

        // ========================== CREATE (ADMIN) ==========================
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            PopulateHouseUnits();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UtilityCharge utility)
        {
            if (utility.HouseUnitId <= 0)
                ModelState.AddModelError("HouseUnitId", "Please select a valid house unit.");

            // Validate that Type is not "Rent"
            if (utility.Type?.Trim().Equals("Rent", StringComparison.OrdinalIgnoreCase) == true)
            {
                ModelState.AddModelError("Type", "Rent cannot be added as a utility. It's automatically included in monthly invoices.");
            }

            if (!ModelState.IsValid)
            {
                PopulateHouseUnits();
                return View(utility);
            }

            utility.IsPaid = false;
            utility.InvoiceId = null;

            // Set billing date to current date if not provided
            if (utility.BillingDate == default(DateTime))
            {
                utility.BillingDate = DateTime.UtcNow;
            }

            _context.UtilityCharges.Add(utility);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{utility.Type} charge added successfully. It will be included in the next invoice.";
            return RedirectToAction(nameof(Index), new { highlightId = utility.Id });
        }

        // ========================== EDIT (ADMIN) ==========================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var utility = await _context.UtilityCharges
                .FirstOrDefaultAsync(u => u.Id == id);

            if (utility == null)
                return NotFound();

            // Don't allow editing if already invoiced
            if (utility.InvoiceId.HasValue)
            {
                TempData["Error"] = "Cannot edit utility charges that are already invoiced.";
                return RedirectToAction(nameof(Index));
            }

            PopulateHouseUnits();
            return View(utility);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UtilityCharge utility)
        {
            if (id != utility.Id)
                return NotFound();

            var existingUtility = await _context.UtilityCharges
                .FirstOrDefaultAsync(u => u.Id == id);

            if (existingUtility == null)
                return NotFound();

            // Don't allow editing if already invoiced
            if (existingUtility.InvoiceId.HasValue)
            {
                TempData["Error"] = "Cannot edit utility charges that are already invoiced.";
                return RedirectToAction(nameof(Index));
            }

            // Validate that Type is not "Rent"
            if (utility.Type?.Trim().Equals("Rent", StringComparison.OrdinalIgnoreCase) == true)
            {
                ModelState.AddModelError("Type", "Rent cannot be added as a utility.");
            }

            if (!ModelState.IsValid)
            {
                PopulateHouseUnits();
                return View(utility);
            }

            existingUtility.Type = utility.Type;
            existingUtility.Amount = utility.Amount;
            existingUtility.HouseUnitId = utility.HouseUnitId;
            existingUtility.BillingDate = utility.BillingDate;
            existingUtility.Description = utility.Description;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Utility charge updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ========================== DELETE (ADMIN) ==========================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var utility = await _context.UtilityCharges
                .Include(u => u.HouseUnit)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (utility == null)
                return NotFound();

            // Don't allow deleting if already invoiced
            if (utility.InvoiceId.HasValue)
            {
                TempData["Error"] = "Cannot delete utility charges that are already invoiced.";
                return RedirectToAction(nameof(Index));
            }

            return View(utility);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var utility = await _context.UtilityCharges.FindAsync(id);

            if (utility == null)
                return NotFound();

            // Don't allow deleting if already invoiced
            if (utility.InvoiceId.HasValue)
            {
                TempData["Error"] = "Cannot delete utility charges that are already invoiced.";
                return RedirectToAction(nameof(Index));
            }

            _context.UtilityCharges.Remove(utility);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Utility charge deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ========================== PAYMENT HISTORY ==========================
        [Authorize(Roles = "Admin,Resident")]
        public async Task<IActionResult> PaymentHistory()
        {
            var userId = _userManager.GetUserId(User);

            if (User.IsInRole("Admin"))
            {
                return View(await _context.Payments
                    .Include(p => p.Invoice)
                    .ThenInclude(i => i.HouseUnit)
                    .OrderByDescending(p => p.PaymentDate)
                    .ToListAsync());
            }

            var resident = await _context.Residents
                .Include(r => r.HouseUnit)
                .FirstOrDefaultAsync(r => r.CreatedBy == userId);

            if (resident == null)
                return Unauthorized();

            return View(await _context.Payments
                .Include(p => p.Invoice)
                .Where(p => p.Invoice.HouseUnitId == resident.HouseUnitId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync());
        }

        // ========================== MONTHLY INVOICE GENERATION (ADMIN) ==========================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GenerateMonthlyInvoices()
        {
            try
            {
                var invoiceCount = await GenerateInvoicesForAllUnits();

                if (invoiceCount > 0)
                {
                    TempData["Success"] = $"Successfully generated {invoiceCount} monthly invoice(s) for occupied units!";
                }
                else
                {
                    TempData["Warning"] = "No invoices were generated. Either all units are vacant or there are no unpaid utilities.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating invoices: {ex.Message}";
            }

            return RedirectToAction("Index", "Invoices");
        }

        private async Task<int> GenerateInvoicesForAllUnits()
        {
            int invoiceCount = 0;

            var units = await _context.Units
                .Where(u => u.PrincipalResidentId != null)
                .ToListAsync();

            foreach (var unit in units)
            {
                // Get unpaid utilities not yet invoiced for this unit
                var utilities = await _context.UtilityCharges
                    .Where(u => u.HouseUnitId == unit.Id &&
                                !u.IsPaid &&
                                u.InvoiceId == null)
                    .ToListAsync();

                // Calculate total
                decimal utilitiesTotal = utilities.Sum(u => u.Amount);
                decimal monthlyRent = unit.MonthlyRent;
                decimal totalAmount = monthlyRent + utilitiesTotal;

                // Create invoice
                var invoice = new Invoice
                {
                    InvoiceNumber = await GenerateInvoiceNumber(),
                    HouseUnitId = unit.Id,
                    IssueDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(7),
                    Amount = totalAmount,
                    Category = $"Rent & Utilities - {DateTime.UtcNow:MMMM yyyy}",
                    IsPaid = false
                };

                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();

                // Add Rent as a utility charge (for PDF breakdown)
                var rentCharge = new UtilityCharge
                {
                    Type = "Rent",
                    HouseUnitId = unit.Id,
                    Amount = monthlyRent,
                    IsPaid = false,
                    InvoiceId = invoice.Id,
                    BillingDate = DateTime.UtcNow,
                    Description = "Monthly Rent"
                };
                _context.UtilityCharges.Add(rentCharge);

                // Link existing utilities to this invoice
                foreach (var utility in utilities)
                {
                    utility.InvoiceId = invoice.Id;
                }

                await _context.SaveChangesAsync();
                invoiceCount++;
            }

            return invoiceCount;
        }

        // ========================== HELPERS ==========================
        private void PopulateHouseUnits()
        {
            var units = _context.Units
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.UnitNumber
                })
                .ToList();

            ViewBag.HouseUnits = units;
        }

        private async Task<string> GenerateInvoiceNumber()
        {
            var year = DateTime.UtcNow.Year;

            var lastInvoice = await _context.Invoices
                .Where(i => i.InvoiceNumber.StartsWith($"INV-{year}-"))
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync();

            int next = lastInvoice == null
                ? 1
                : int.Parse(lastInvoice.InvoiceNumber.Split('-').Last()) + 1;

            return $"INV-{year}-{next:D4}";
        }
    }
}