using EMS.Data;
using EMS.Data.Seed;
using EMS.Models.Admin;
using EMS.Models.Estate;
using EMS.Models.Estate.ViewModels;
using Microsoft.AspNetCore.Authorization;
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
    public class VehiclesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VehiclesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Estate/Vehicles
        public async Task<IActionResult> Index(int id)
        {
            var applicationDbContext = 
                _context.Vehicles
                .Where(v=>v.HouseUnitId==id)
                .Include(v => v.HouseUnit)
                .Include(v => v.OwnerResident)
                .Include(v => v.User);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Estate/Vehicles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles
                .Include(v => v.HouseUnit)
                .Include(v => v.OwnerResident)
                .Include(v => v.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        // GET: Estate/Vehicles/Create
        public IActionResult Create(int id)
        {
            var vm = new VehicleViewModel
            {
                Makes = VehicleSeedData.VehicleMakes.Select(m => new SelectListItem { Value = m, Text = m }),
                Models = VehicleSeedData.VehicleModels["Toyota"].Select(m => new SelectListItem { Value = m, Text = m }), // Default
                Colors = VehicleSeedData.VehicleColors.Select(c => new SelectListItem { Value = c, Text = c })
            };

            ViewBag.HouseUnits = new SelectList(_context.Units, "Id", "UnitNumber",id);
            ViewBag.Residents = new SelectList(_context.Residents, "Id", "FullName");


            return View(vm);
        }

        // POST: Estate/Vehicles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,RegistrationNumber,Make,Model,Color,RegisteredDate,IsActive,HouseUnitId,OwnerResidentId,CreatedBy")] Vehicle vehicle)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vehicle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "Id", vehicle.HouseUnitId);
            ViewData["OwnerResidentId"] = new SelectList(_context.Residents, "Id", "Id", vehicle.OwnerResidentId);
            ViewData["CreatedBy"] = new SelectList(_context.Set<ApplicationUser>(), "Id", "Id", vehicle.CreatedBy);
            return View(vehicle);
        }

        // GET: Estate/Vehicles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound();
            }
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "Id", vehicle.HouseUnitId);
            ViewData["OwnerResidentId"] = new SelectList(_context.Residents, "Id", "Id", vehicle.OwnerResidentId);
            ViewData["CreatedBy"] = new SelectList(_context.Set<ApplicationUser>(), "Id", "Id", vehicle.CreatedBy);
            return View(vehicle);
        }

        // POST: Estate/Vehicles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,RegistrationNumber,Make,Model,Color,RegisteredDate,IsActive,HouseUnitId,OwnerResidentId,CreatedBy")] Vehicle vehicle)
        {
            if (id != vehicle.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vehicle);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehicleExists(vehicle.Id))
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
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "Id", vehicle.HouseUnitId);
            ViewData["OwnerResidentId"] = new SelectList(_context.Residents, "Id", "Id", vehicle.OwnerResidentId);
            ViewData["CreatedBy"] = new SelectList(_context.Set<ApplicationUser>(), "Id", "Id", vehicle.CreatedBy);
            return View(vehicle);
        }

        // GET: Estate/Vehicles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles
                .Include(v => v.HouseUnit)
                .Include(v => v.OwnerResident)
                .Include(v => v.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        // POST: Estate/Vehicles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                _context.Vehicles.Remove(vehicle);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VehicleExists(int id)
        {
            return _context.Vehicles.Any(e => e.Id == id);
        }

        [HttpGet]
        public IActionResult GetModelsByMake(string make)
        {
            if (VehicleSeedData.VehicleModels.TryGetValue(make, out var models))
            {
                return Json(models);
            }
            return Json(new List<string>());
        }
    }
}
