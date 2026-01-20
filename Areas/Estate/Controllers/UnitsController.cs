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
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    [Authorize(Roles = "Admin,Manager,Resident")]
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
        public async Task<IActionResult> Index(int? blockId)
        {
            IQueryable<HouseUnit> unitsQuery = _context.Units
                .Include(u => u.Blocks)
                .Include(u => u.Residents) 
                .Include(u => u.Vehicles)   
                .AsQueryable();

            if (blockId.HasValue)
            {
                unitsQuery = unitsQuery.Where(u => u.BlockId == blockId.Value);

                var block = await _context.Blocks
                    .FirstOrDefaultAsync(b => b.Id == blockId.Value);

                ViewBag.BlockName = block?.Name ?? "Unknown Block";
            }
            else
            {
                ViewBag.BlockName = "All Blocks";
            }

            var units = await unitsQuery.ToListAsync();

            if (!units.Any())
                ViewBag.Message = "No units found for this block.";

            return View(units);
        }


        public async Task<IActionResult> Blocks()
        {
            var blocks = await _context.Units
                .Include(u => u.PrincipalResident)
                .Include(u => u.Vehicles)
                .GroupBy(u => u.BlockId)
                .Select(g => new
                {
                    Block = g.Key,
                    Units = g.ToList()
                })
                .ToListAsync();

            return View(blocks);
        }
        public async Task<IActionResult> ViewByBlocks(int id)
        {
            // Find any unit within the block to identify which block we’re dealing with
            var selectedUnit = await _context.Units
                .Include(u => u.Residents)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (selectedUnit == null)
                return NotFound();

            
            var blockUnits = await _context.Units
                .Where(u => u.BlockId == selectedUnit.BlockId)
                .Include(u => u.Residents)
                .Include(u => u.Vehicles)  
                .ToListAsync();


            var block = await _context.Blocks
                .FirstOrDefaultAsync(b => b.Id == selectedUnit.BlockId);

            ViewBag.BlockName = block?.Name ?? $"Block {selectedUnit.BlockId}";
            ViewBag.BlockId = selectedUnit.BlockId;

            return View(blockUnits);
        }


        // GET: Estate/Units/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                if (User.IsInRole("Resident"))
                    return RedirectToAction("MyUnit");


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

            var blocks = _context.Blocks
               .Select(b => new { b.Name, b.Id })
               .ToList();

           
            ViewBag.Blocks = new SelectList(blocks, "Id", "Name");

            return View(new HouseUnit());
        }


        // POST: Estate/Units/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HouseUnit unit)
        {
            var currentUserId = _userService.GetCurrentUserId();
            unit.CreatedBy = currentUserId;

            if (ModelState.IsValid)
            {
                _context.Add(unit);
                await _context.SaveWithAuditAsync(_auditService);
                return RedirectToAction(nameof(Index));
            }

            var blocks = await _context.Blocks
               .Select(b => new { b.Name, b.Id })
               .ToListAsync();

            ViewBag.Blocks = new SelectList(blocks, "Id", "Name");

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
                    existingUnit.BlockId = houseUnit.BlockId;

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
        [Authorize(Roles = "Resident")]
        public async Task<IActionResult> MyUnit()
        {
            var currentUserId = User.Identity.Name;

            // Force client-side evaluation if Email is unmapped
            var resident = _context.Residents
                .Include(r => r.HouseUnit)
                    .ThenInclude(u => u.Residents)
                .Include(r => r.HouseUnit)
                    .ThenInclude(u => u.PrincipalResident)
                .FirstOrDefault(r => r.CreatedBy== currentUserId);

            if (resident == null || resident.HouseUnit == null)
            {
                TempData["ErrorMessage"] = "You are not assigned to a unit yet.";
                return RedirectToAction("Index", "Home");
            }

            // Load utilities
            ViewBag.Utilities = _context.UtilityCharges
                .Where(u => u.HouseUnitId == resident.HouseUnitId)
                .ToList();

            return View("Details", resident.HouseUnit);
        }
    
        private bool HouseUnitExists(int id)
        {
            return _context.Units.Any(e => e.Id == id);
        }
    }
}
