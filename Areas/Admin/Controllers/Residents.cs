using EMS.Data;
using EMS.Models.Estate;
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EMS.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ResidentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResidentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: List all residents
        public async Task<IActionResult> Index()
        {
            var residents = await _context.Residents
                .Include(r => r.HouseUnit)
                .Include(r => r.User)
                .ToListAsync();

            return View(residents);
        }

        // GET: Register new resident
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Units = new SelectList(_context.Units, "Id", "UnitName");
            ViewBag.Relationships = Enum.GetValues(typeof(Relationship));
            return View();
        }

        // POST: Save resident
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Resident model)
        {
            if (ModelState.IsValid)
            {
                _context.Residents.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Resident registered successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Units = new SelectList(_context.Units, "Id", "UnitName", model.HouseUnitId);
            ViewBag.Relationships = Enum.GetValues(typeof(Relationship));
            return View(model);
        }

        // GET: Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var resident = await _context.Residents.FindAsync(id);
            if (resident == null) return NotFound();

            ViewBag.Units = new SelectList(_context.Units, "Id", "UnitName", resident.HouseUnitId);
            ViewBag.Relationships = Enum.GetValues(typeof(Relationship));
            return View(resident);
        }

        // POST: Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Resident model)
        {
            if (ModelState.IsValid)
            {
                _context.Residents.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Resident details updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Units = new SelectList(_context.Units, "Id", "UnitName", model.HouseUnitId);
            ViewBag.Relationships = Enum.GetValues(typeof(Relationship));
            return View(model);
        }

        // POST: Delete Resident
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var resident = await _context.Residents.FindAsync(id);
            if (resident != null)
            {
                _context.Residents.Remove(resident);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Resident removed successfully!";
            }

            return RedirectToAction(nameof(Index));
        }
        //[Authorize(Roles = "Resident")]
        //public IActionResult Details(int unitId)
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    var loggedInResident = _context.Residents
        //        .FirstOrDefault(r => r.ApplicationUserId == userId);

        //    if (loggedInResident == null || loggedInResident.HouseUnitId != unitId)
        //    {
        //        return Forbid();
        //    }

        //    var residentsInUnit = _context.Residents
        //        .Where(r => r.HouseUnitId == unitId && r.IsActive)
        //        .Include(r => r.HouseUnit)
        //        .ToList();

        //    return View(residentsInUnit);
        //}

    }
}
