using EMS.Data;
using EMS.Models.Accounts;
using EMS.Models.Admin;
using EMS.Models.Estate;
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EMS.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Resident")]
    public class InvoicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InvoicesController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ===============================
        // ADMIN – ALL INVOICES
        // ===============================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var invoices = await _context.Invoices
                .Include(i => i.HouseUnit)
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();

            return View(invoices);
        }

        // ===============================
        // RESIDENT – MY INVOICES
        // ===============================
        [Authorize(Roles = "Resident")]
        public async Task<IActionResult> MyInvoices()
        {
            var userId = _userManager.GetUserId(User);

            var resident = await _context.Residents
                .Include(r => r.HouseUnit)
                .FirstOrDefaultAsync(r => r.CreatedBy == userId);

            if (resident == null)
                return Unauthorized();

            var invoices = await _context.Invoices
                .Include(i => i.UtilityCharges)
                .Where(i => i.HouseUnitId == resident.HouseUnitId)
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();

            var vm = invoices.Select(i => new ResidentInvoiceViewModel
            {
                InvoiceId = i.Id,
                InvoiceNumber = i.InvoiceNumber,
                IssueDate = i.IssueDate,
                DueDate = i.DueDate,
                Amount = i.Amount,
                IsPaid = i.IsPaid,
                Utilities = i.UtilityCharges.OrderBy(u => u.Type).ToList()
            }).ToList();

            ViewBag.CanPay = resident.IsPrincipal; // only principal resident can pay
            return View(vm);
        }


        // ===============================
        // GENERATE MONTHLY INVOICES (ADMIN)
        // ===============================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GenerateMonthlyInvoices()
        {
            var houseUnits = await _context.Units.ToListAsync();

            foreach (var unit in houseUnits)
            {
                var unpaidUtilities = await _context.UtilityCharges
                    .Where(u => u.HouseUnitId == unit.Id && !u.IsPaid)
                    .ToListAsync();

                if (!unpaidUtilities.Any())
                    continue;

                var invoice = new Invoice
                {
                    InvoiceNumber = GenerateInvoiceNumber(),
                    HouseUnitId = unit.Id,
                    IssueDate = DateTime.Today,
                    DueDate = DateTime.Today.AddDays(7),
                    Amount = unpaidUtilities.Sum(u => u.Amount),
                    IsPaid = false
                };

                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();

                foreach (var utility in unpaidUtilities)
                {
                    utility.InvoiceId = invoice.Id;
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // ===============================
        // PAYMENT OPTIONS
        // ===============================
        [Authorize(Roles = "Resident")]
        public async Task<IActionResult> Pay(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.UtilityCharges)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null || invoice.IsPaid)
                return NotFound();

            return View(invoice); // show invoice details with utilities
        }


        // ===============================
        // CONFIRM PAYMENT
        // ===============================
        [Authorize(Roles = "Resident")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPayment(int invoiceId, string method, string transactionId)
        {
            var invoice = await _context.Invoices
                .Include(i => i.UtilityCharges)
                .FirstOrDefaultAsync(i => i.Id == invoiceId);

            if (invoice == null || invoice.IsPaid)
                return NotFound();

            // Mark invoice as paid
            invoice.IsPaid = true;

            // Mark all linked utilities as paid
            foreach (var u in invoice.UtilityCharges)
            {
                u.IsPaid = true;
            }

            // Create payment record
            var payment = new Payment
            {
                InvoiceId = invoice.Id,
                Amount = invoice.Amount,
                Method = method,
                TransactionId = transactionId,
                PaymentDate = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Invoice {invoice.InvoiceNumber} paid successfully!";
            return RedirectToAction(nameof(MyInvoices));
        }

        // ===============================
        // HELPERS
        // ===============================
        private string GenerateInvoiceNumber()
        {
            return $"INV-{DateTime.Now:yyyyMMddHHmmss}";
        }
        private decimal GetUtilityAmount(int unitId, string type, int month, int year)
        {
            return _context.UtilityCharges
                .Where(u =>
                    u.HouseUnitId == unitId &&
                    u.Type == type &&
                    u.BillingDate.Month == month &&
                    u.BillingDate.Year == year)
                .Sum(u => (decimal?)u.Amount) ?? 0;
        }

    }
}
