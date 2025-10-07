using EMS.Data;
using EMS.Data.Extensions;
using EMS.Models.Estate;
using EMS.Services;
using EMS.Services.Audit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    [Authorize(Roles = "Admin,Manager")]
    public class UnitsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly IAuditService _auditService;
        public UnitsController(ApplicationDbContext context,IUserService userService, IAuditService auditService)
        {
            _context = context;
            _userService = userService;
            _auditService = auditService;
        }

        // GET: Estate/Units
        public async Task<IActionResult> Index()
        {
            return View(await _context.Units.ToListAsync());
        }

        // GET: Estate/Units/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var houseUnit = await _context.Units
                .FirstOrDefaultAsync(m => m.Id == id);
            if (houseUnit == null)
            {
                return NotFound();
            }

            return View(houseUnit);
        }

        // GET: Estate/Units/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Estate/Units/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HouseUnit unit)
        {
            var currentUserId = _userService.GetCurrentUserId();
            unit.CreatedBy=currentUserId;

            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    Console.WriteLine($"Property: {state.Key}, Error: {error.ErrorMessage}");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(unit);
                //await using var transaction = await _context.Database.BeginTransactionAsync();

                //await _auditService.LogEntityChangesAsync(_context); // prepare log entries
                //await _context.SaveChangesAsync();                   // commit both
                //await transaction.CommitAsync();

                await _context.SaveWithAuditAsync(_auditService);

                //await _auditService.LogAsync(AuditActions.Create, "HouseUnits", currentUserId, "Created a House Unit");


                return RedirectToAction(nameof(Index));
            }
            return View(unit);
        }

        // GET: Estate/Units/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var houseUnit = await _context.Units.FindAsync(id);
            if (houseUnit == null)
            {
                return NotFound();
            }
            return View(houseUnit);
        }

        // POST: Estate/Units/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UnitNumber,Block")] HouseUnit houseUnit)
        {
            if (id != houseUnit.Id)
            {
                return NotFound();
            }

            var currentUserId = _userService.GetCurrentUserId();
            houseUnit.CreatedBy = currentUserId;

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUnit = await _context.Units.FindAsync(id);
                    if (existingUnit == null) return NotFound();

                    // Update only the fields that can change
                    existingUnit.UnitNumber = houseUnit.UnitNumber;
                    existingUnit.Block = houseUnit.Block;

                    await _context.SaveWithAuditAsync(_auditService);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HouseUnitExists(houseUnit.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(houseUnit);
        }

        // GET: Estate/Units/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var houseUnit = await _context.Units
                .FirstOrDefaultAsync(m => m.Id == id);
            if (houseUnit == null)
            {
                return NotFound();
            }

            return View(houseUnit);
        }

        // POST: Estate/Units/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var houseUnit = await _context.Units.FindAsync(id);
            if (houseUnit != null)
            {
                _context.Units.Remove(houseUnit);
            }

            await _context.SaveWithAuditAsync(_auditService);
            return RedirectToAction(nameof(Index));
        }
        private bool HouseUnitExists(int id)
        {
            return _context.Units.Any(e => e.Id == id);
        }
    }
}
