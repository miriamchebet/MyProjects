using EMS.Data;
using EMS.Data.Extensions;
using EMS.Models.Accounts;
using EMS.Models.Estate;
using EMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel;
using EMS.Models.ViewModels;

namespace EMS.Controllers
{
    [Area("Estate")]
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        //private readonly IUserService _userService;
        private readonly IAuditService _auditService;

        public PaymentsController(ApplicationDbContext context,IAuditService auditService)
        {
            _context = context;
            //_userService = userService;
            _auditService = auditService;
        }

        // GET: Payments
        public async Task<IActionResult> Index()
        {
            //var payments = await _context.Payments
            //    .Include(p => p.Invoice)
            //    .OrderByDescending(p => p.PaymentDate)
            //    .ToListAsync();

            //ViewBag.PageTitle = "All Payments";
            //return View(payments);

            var dbPayments = await _context.Payments
    .Include(p => p.Invoice)
    .Select(p => new PaymentViewModel
    {
        TransactionId = p.TransactionId,
        PaymentDate = p.PaymentDate,
        Amount = Math.Round(p.Amount, 2),
        Method = p.Method,
        InvoiceNumber = p.Invoice != null ? p.Invoice.InvoiceNumber : "N/A",
        IsPaid = p.Invoice != null && p.Invoice.IsPaid,
        Category = p.Invoice != null ? p.Invoice.Category : "N/A",
        UtilityType = p.Invoice != null && p.Invoice.Category == "Utility"
                ? string.Join(", ", _context.UtilityCharges
                    .Where(u => u.HouseUnitId == p.Invoice.HouseUnitId)
                    .Select(u => u.Type))
                : "N/A"
    })

    .ToListAsync();

            var utilityCharges = await (
                from u in _context.UtilityCharges
                join i in _context.Invoices on u.HouseUnitId equals i.HouseUnitId
                where i.Category == "Utility" && !_context.Payments.Any(p => p.InvoiceId == i.Id)
                select new PaymentViewModel
                {
                    TransactionId = $"AUTO-{u.Id}",
                    PaymentDate = (DateTime)u.BillingDate,
                    Amount = u.Amount,
                    Method = "Utility Charge",
                    InvoiceNumber = i.InvoiceNumber,
                    UtilityType = u.Type


                }
            ).ToListAsync();

            var allPayments = dbPayments
                .Select(p => new PaymentViewModel
                {
                    TransactionId = p.TransactionId,
                    PaymentDate = p.PaymentDate,
                    Amount = p.Amount,
                    Method = p.Method,
                    InvoiceNumber = p.InvoiceNumber
                })
                .Concat(utilityCharges)
                .OrderByDescending(p => p.PaymentDate)
                .ToList();

            ViewBag.PageTitle = "All Payments (Including Utility Charges)";

            return View(allPayments);

        }

        // GET: Payments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var payment = await _context.Payments
                .Include(p => p.Invoice)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (payment == null) return NotFound();

            return View(payment);
        }

        // GET: Payments/Create
        public IActionResult Create()
        {
            ViewData["InvoiceId"] = new SelectList(_context.Invoices, "Id", "InvoiceNumber");
            return View();
        }

        // POST: Payments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TransactionId,PaymentDate,Amount,Method,InvoiceId")] Payment payment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(payment);
                await _context.SaveWithAuditAsync(_auditService);
                //await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["InvoiceId"] = new SelectList(_context.Invoices, "Id", "InvoiceNumber", payment.InvoiceId);
            return View(payment);
        }

        // GET: Payments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var payment = await _context.Payments.FindAsync(id);
            if (payment == null) return NotFound();

            ViewData["InvoiceId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Invoices, "Id", "InvoiceNumber", payment.InvoiceId);
            return View(payment);
        }

        // POST: Payments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TransactionId,PaymentDate,Amount,Method,InvoiceId")] Payment payment)
        {
            if (id != payment.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(payment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaymentExists(payment.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["InvoiceId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Invoices, "Id", "InvoiceNumber", payment.InvoiceId);
            return View(payment);
        }

        // GET: Payments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var payment = await _context.Payments
                .Include(p => p.Invoice)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (payment == null) return NotFound();

            return View(payment);
        }

        // POST: Payments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PaymentExists(int id)
        {
            return _context.Payments.Any(e => e.Id == id);
        }

        public IActionResult PaymentOptions()
        {
            return View();
        }

        public IActionResult Mpesa()
        {
            return View();
        }

        // Card Payment Page
        public IActionResult Card()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ProcessMpesa()
        {
            ViewBag.Amount = 0;
            return View();
        }

        [HttpPost]
        public IActionResult ProcessMpesa(string phone, decimal amount)
        {

            TempData["msg"] = "STK Push sent to " + phone;

            return RedirectToAction("PaymentOptions");
        }

    }
}
