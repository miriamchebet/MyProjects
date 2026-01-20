using EMS.Data;
using EMS.Models.Accounts; // Invoice is here
using EMS.Models.Admin;
using EMS.Models.Estate;   // UtilityCharge is here
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    [Authorize(Roles = "Admin,Resident")]
    public class InvoicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InvoicesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =========================
        // INDEX
        // =========================
        public async Task<IActionResult> Index()
        {
            // ================= ADMIN =================
            if (User.IsInRole("Admin"))
            {
                var adminInvoices = await _context.Invoices
                    .Include(i => i.HouseUnit)
                    .OrderByDescending(i => i.IssueDate)
                    .Select(i => new InvoiceViewModel
                    {
                        Id = i.Id,
                        InvoiceNumber = i.InvoiceNumber,
                        Category = i.Category,
                        Amount = i.Amount,
                        IssueDate = i.IssueDate,
                        DueDate = i.DueDate,
                        IsPaid = i.IsPaid,
                        UnitNumber = i.HouseUnit.UnitNumber
                    })
                    .ToListAsync();

                ViewBag.IsAdmin = true;
                return View(adminInvoices);
            }

            // ================= RESIDENT =================
            var userId = _userManager.GetUserId(User);

            var resident = await _context.Residents
                .Include(r => r.HouseUnit)
                .FirstOrDefaultAsync(r => r.CreatedBy == userId);

            if (resident == null)
                return Unauthorized();

            var invoices = await _context.Invoices
                .Where(i => i.HouseUnitId == resident.HouseUnitId)
                .OrderByDescending(i => i.IssueDate)
                .Select(i => new InvoiceViewModel
                {
                    Id = i.Id,
                    InvoiceNumber = i.InvoiceNumber,
                    Category = i.Category,
                    Amount = i.Amount,
                    IssueDate = i.IssueDate,
                    DueDate = i.DueDate,
                    IsPaid = i.IsPaid
                })
                .ToListAsync();

            ViewBag.CanPay = resident.IsPrincipal;
            return View(invoices);
        }

        // =========================
        // DETAILS
        // =========================
        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.HouseUnit)
                .Include(i => i.UtilityCharges)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
                return NotFound();

            // Check if resident is authorized to view this invoice
            if (User.IsInRole("Resident"))
            {
                var userId = _userManager.GetUserId(User);
                var resident = await _context.Residents
                    .FirstOrDefaultAsync(r => r.CreatedBy == userId);

                if (resident == null || resident.HouseUnitId != invoice.HouseUnitId)
                    return Unauthorized();
            }

            return View(invoice);
        }

        // =========================
        // PAY INVOICE (RESIDENT)
        // =========================
        [Authorize(Roles = "Resident")]
        public async Task<IActionResult> Pay(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.HouseUnit)
                .Include(i => i.UtilityCharges)
                .FirstOrDefaultAsync(i => i.Id == id && !i.IsPaid);

            if (invoice == null)
                return NotFound();

            // Verify resident is authorized and is principal
            var userId = _userManager.GetUserId(User);
            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.CreatedBy == userId);

            if (resident == null || resident.HouseUnitId != invoice.HouseUnitId)
                return Unauthorized();

            if (!resident.IsPrincipal)
            {
                TempData["Error"] = "Only principal residents can make payments.";
                return RedirectToAction(nameof(Index));
            }

            return View(invoice);
        }

        [HttpPost]
        [Authorize(Roles = "Resident")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPayment(int invoiceId, string transactionId, string method)
        {
            var invoice = await _context.Invoices
                .Include(i => i.UtilityCharges)
                .FirstOrDefaultAsync(i => i.Id == invoiceId && !i.IsPaid);

            if (invoice == null)
                return NotFound();

            // Verify resident is authorized
            var userId = _userManager.GetUserId(User);
            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.CreatedBy == userId);

            if (resident == null || resident.HouseUnitId != invoice.HouseUnitId || !resident.IsPrincipal)
                return Unauthorized();

            // Mark invoice as paid
            invoice.IsPaid = true;

            // Mark all associated utilities as paid
            foreach (var utility in invoice.UtilityCharges)
            {
                utility.IsPaid = true;
            }

            // Create payment record
            _context.Payments.Add(new Payment
            {
                InvoiceId = invoice.Id,
                Amount = invoice.Amount,
                Method = method,
                TransactionId = transactionId,
                PaymentDate = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Payment of KES {invoice.Amount:N2} processed successfully!";
            return RedirectToAction("PaymentHistory", "Utilities");
        }

        // =========================
        // DOWNLOAD PDF
        // =========================
        [HttpGet]
        [Authorize(Roles = "Admin,Resident")]
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.HouseUnit)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
                return NotFound();

            // Manually load utility charges
            var utilityCharges = await _context.Set<UtilityCharge>()
                .Where(uc => uc.InvoiceId == id)
                .ToListAsync();

            byte[] pdfBytes = GenerateInvoicePdf(invoice, utilityCharges);

            return File(
                pdfBytes,
                "application/pdf",
                $"Invoice-{invoice.InvoiceNumber}.pdf"
            );
        }

        private byte[] GenerateInvoicePdf(Invoice invoice, List<UtilityCharge> utilityCharges)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // ================= HEADER =================
                    page.Header()
                        .Text("INVOICE")
                        .FontSize(20)
                        .Bold()
                        .AlignCenter();

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        // ===== BASIC INFO =====
                        col.Item().Text($"Invoice No: {invoice.InvoiceNumber}");
                        col.Item().Text($"Unit: {invoice.HouseUnit?.UnitNumber}");
                        col.Item().Text($"Issue Date: {invoice.IssueDate:dd MMM yyyy}");
                        col.Item().Text($"Due Date: {invoice.DueDate:dd MMM yyyy}");

                        col.Item().LineHorizontal(1);

                        // ===== UTILITIES TABLE =====
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();      // Description
                                columns.ConstantColumn(120);  // Amount
                            });

                            // ---- TABLE HEADER ----
                            table.Header(header =>
                            {
                                header.Cell().Text("Description").Bold();
                                header.Cell().AlignRight().Text("Amount (KES)").Bold();
                            });

                            // Display utility charges if they exist
                            if (utilityCharges != null && utilityCharges.Any())
                            {
                                foreach (var charge in utilityCharges.OrderBy(c => c.Type))
                                {
                                    table.Cell().Text(charge.Type);
                                    table.Cell().AlignRight().Text(charge.Amount.ToString("N2"));
                                }
                            }
                            else
                            {
                                // Fallback
                                table.Cell().Text(invoice.Category ?? "Charges");
                                table.Cell().AlignRight().Text(invoice.Amount.ToString("N2"));
                            }

                            // Total row - ALWAYS use invoice.Amount
                            table.Cell().Text("TOTAL").Bold();
                            table.Cell().AlignRight().Text(invoice.Amount.ToString("N2")).Bold();
                        });

                        col.Item().LineHorizontal(1);

                        col.Item()
                            .Text($"Status: {(invoice.IsPaid ? "PAID" : "PENDING")}")
                            .Bold();
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Generated on {DateTime.Now:dd MMM yyyy}");
                });
            });

            return document.GeneratePdf();
        }
    }
}