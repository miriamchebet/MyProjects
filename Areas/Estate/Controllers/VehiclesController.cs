using EMS.Data;
using EMS.Data.Seed;
using EMS.Models.Estate;
using EMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    [Authorize(Roles = "Admin,Manager")]
    public class VehiclesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuditService _auditService;

        public VehiclesController(ApplicationDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // ✅ View all vehicles or filter by block
        public async Task<IActionResult> Index(int? blockId)
        {
            var vehicles = _context.Vehicles
                .Include(v => v.HouseUnit)
                    .ThenInclude(u => u.Blocks)
                .Include(v => v.OwnerResident)
                .OrderByDescending(v => v.Id)
                .AsQueryable();

            if (blockId.HasValue && blockId > 0)
            {
                vehicles = vehicles.Where(v => v.HouseUnit.Blocks.Id == blockId);

                var block = await _context.Blocks.FindAsync(blockId);
                ViewBag.PageTitle = $"Vehicles in Block {block?.Name}";
                ViewBag.BlockId = blockId;
                ViewBag.BlockName = block?.Name;
            }
            else
            {
                ViewBag.PageTitle = "All Registered Vehicles";
            }

            return View(await vehicles.ToListAsync());
        }

        // ✅ View vehicles in a specific unit
        public async Task<IActionResult> UnitVehicles(int id)
        {
            var unit = await _context.Units
                    .Include(u => u.Vehicles)
                    .FirstOrDefaultAsync(u => u.Id == id);
                //.FindAsync(id);

            var vehicles = await _context.Vehicles
                .Where(v => v.HouseUnitId == id)
                .Include(v => v.HouseUnit)
                .Include(v => v.OwnerResident)
                .OrderByDescending(v => v.Id)
                .ToListAsync();

            ViewBag.PageTitle = $"Vehicles for Unit {unit?.UnitNumber}";
            ViewBag.UnitNumber = unit?.UnitNumber;
            ViewBag.HouseUnitId = id;

            return View("Index", vehicles);
        }

        // ✅ View vehicles in a block
        public async Task<IActionResult> BlockVehicles(int blockId)
        {
            var block = await _context.Blocks.FindAsync(blockId);

            var vehicles = await _context.Vehicles
                .Include(v => v.HouseUnit)
                    .ThenInclude(u => u.Blocks)
                .Include(v => v.OwnerResident)
                .Where(v => v.HouseUnit.Blocks.Id == blockId)
                .OrderByDescending(v => v.Id)
                .ToListAsync();

            ViewBag.PageTitle = $"Vehicles in Block {block?.Name}";
            ViewBag.BlockId = blockId;
            ViewBag.BlockName = block?.Name;

            return View("Index", vehicles);
        }

        // ==========================================
        // GET: Create Vehicle
        // ==========================================
        [HttpGet]
        public IActionResult Create(int? houseUnitId)
        {
            var vehicle = new Vehicle
            {
                HouseUnitId = houseUnitId ?? 0,
                OwnerResidentId = 0
            };

            LoadDropdowns(vehicle.HouseUnitId);
            ViewBag.PageTitle = "Register Vehicle";

            return View(vehicle);
        }


        // ==========================================
        // POST: Create Vehicle
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vehicle vehicle)
        {

            if (_context.Vehicles.Any(v => v.RegistrationNumber == vehicle.RegistrationNumber))
            {
                ModelState.AddModelError("RegistrationNumber", "This plate number already exists.");
            }

            if (vehicle.HouseUnitId == 0)
            {
                ModelState.AddModelError("HouseUnitId", "Please select a House Unit.");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns(vehicle.HouseUnitId);
                ViewBag.PageTitle = "Register Vehicle";
                return View(vehicle);
            }

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Vehicle registered successfully!";


            if (vehicle.HouseUnitId > 0)
            {
                return RedirectToAction(nameof(UnitVehicles), new { id = vehicle.HouseUnitId });
            }

            return RedirectToAction(nameof(Index));
        }


        // ✅ GET: Vehicle details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vehicle = await _context.Vehicles
                .Include(v => v.HouseUnit)
                .Include(v => v.OwnerResident)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vehicle == null) return NotFound();

            ViewBag.PageTitle = "Vehicle Details";
            return View(vehicle);
        }

        // ✅ GET: Delete confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var vehicle = await _context.Vehicles
                .Include(v => v.HouseUnit)
                .Include(v => v.OwnerResident)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vehicle == null) return NotFound();

            ViewBag.PageTitle = "Delete Vehicle";
            return View(vehicle);
        }

        // ✅ POST: Delete vehicle
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                _context.Vehicles.Remove(vehicle);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Vehicle deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ✅ GET: Edit vehicle
        public async Task<IActionResult> Edit(int? id)
        {
          
            if (id == null) return NotFound();

            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null) return NotFound();

            LoadDropdowns(vehicle.HouseUnitId);
            ViewBag.PageTitle = "Edit Vehicle";
            return View(vehicle);
        }

        // ✅ POST: Edit vehicle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Vehicle vehicle)
        {
            if (_context.Vehicles.Any(v => v.RegistrationNumber == vehicle.RegistrationNumber && v.Id != id))
            {
                ModelState.AddModelError("RegistrationNumber", "This plate number already exists.");
            }
            if (id != vehicle.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                LoadDropdowns(vehicle.HouseUnitId);
                return View(vehicle);
            }

            _context.Update(vehicle);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Vehicle updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ✅ Dropdown data loader
        private void LoadDropdowns(int? unitId)
        {
            ViewBag.Makes = VehicleSeedData.VehicleMakes
                .Select(m => new SelectListItem { Value = m, Text = m });

            ViewBag.Models = VehicleSeedData.VehicleModels
                .SelectMany(m => m.Value)
                .Select(model => new SelectListItem { Value = model, Text = model });

            ViewBag.Colors = VehicleSeedData.VehicleColors
                .Select(c => new SelectListItem { Value = c, Text = c });

            ViewBag.Residents = new SelectList(
                _context.Residents.Where(r => r.HouseUnitId == unitId),
                "Id", "FullName"
            );
            ViewBag.Users = new SelectList(
      _context.Users.OrderBy(u => u.Email),
      "Id", "Email"
  );
        

        ViewBag.HouseUnitId = new SelectList(_context.Units, "Id", "UnitNumber", unitId);
        }

        private bool VehicleExists(int id) =>
            _context.Vehicles.Any(e => e.Id == id);
    }
}
