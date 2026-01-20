using EMS.Data;
using EMS.Data.Extensions;
using EMS.Helpers;
using EMS.Models;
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

namespace EMS.Area.Estate.Controllers
{
    [Area("Estate")]
    public class BillsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BillsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bills
        public async Task<IActionResult> Index()
        {
            var bills = _context.Bills.Include(b => b.Resident);
            return View(await bills.ToListAsync());
        }

        // GET: Bills/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var bill = await _context.Bills
                .Include(b => b.Resident)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (bill == null)
                return NotFound();

            return View(bill);
        }

        // GET: Bills/Create
        public IActionResult Create()
        {
            ViewData["Residents"] = _context.Residents.ToList();
            return View();
        }

        // POST: Bills/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Bills bill)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bill); // Adds new record
                await _context.SaveChangesAsync(); // Saves to DB
                return RedirectToAction(nameof(Index));
            }

            ViewData["Residents"] = _context.Residents.ToList();
            return View(bill);
        }

        // GET: Bills/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var bill = await _context.Bills.FindAsync(id);
            if (bill == null)
                return NotFound();

            ViewData["Residents"] = _context.Residents.ToList();
            return View(bill);
        }

        // POST: Bills/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Bills bill)
        {
            if (id != bill.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bill);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Bills.Any(e => e.Id == bill.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["Residents"] = _context.Residents.ToList();
            return View(bill);
        }

        // GET: Bills/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var bill = await _context.Bills
                .Include(b => b.Resident)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (bill == null)
                return NotFound();

            return View(bill);
        }

        // POST: Bills/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bill = await _context.Bills.FindAsync(id);
            if (bill != null)
            {
                _context.Bills.Remove(bill);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
