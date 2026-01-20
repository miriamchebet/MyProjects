using EMS.Data;
using EMS.Data.Extensions;
using EMS.Helpers;
using EMS.Models.Estate;
using EMS.Models.ViewModels;
using EMS.Services;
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
    public class OwnershipController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly IAuditService _auditService;

        public OwnershipController(ApplicationDbContext context, IUserService userService, IAuditService auditService)
        {
            _context = context;
            _userService = userService;
            _auditService = auditService;
        }

        // GET: Estate/Ownership
        public async Task<IActionResult> Index(int id)
        {
            var applicationDbContext = _context.Ownership
                .Where(x => x.HomeownerId == id)
                .Include(o => o.Homeowner)
                .Include(o => o.HouseUnit);

            ViewData["Id"]= id;

            return View(await applicationDbContext.ToListAsync());
        }

        [HttpGet("Estate/Ownership/Details/{ho}/{hu}")]

        public async Task<IActionResult> Details(int ho, int hu)
        {
            var ownership = await _context.Ownership
                .Include(o => o.Homeowner)
                .Include(o => o.HouseUnit)
                .FirstOrDefaultAsync(o => o.HomeownerId == ho && o.HouseUnitId == hu);

            if (ownership == null)
                return NotFound();

            return View(ownership);
        }


        // GET: Estate/Ownership/Create
        public IActionResult Create(int id)
        {
            Ownership ownership = new Ownership
            {
                HomeownerId = id
            };

            ViewData["Id"] = id;

            // ✅ Only include units where total ownership < 100%
            //var availableUnits = _context.Units
            //    .Where(u => _context.Ownership
            //        .Where(o => o.HouseUnitId == u.Id)
            //        .Sum(o => o.OwnershipPercentage) < 100)
            //    .ToList();

            var availableUnits = _context.Units
    .Where(u => !_context.Ownership.Any(o => o.HouseUnitId == u.Id))
    .ToList();


            ViewData["HouseUnitId"] = new SelectList(availableUnits, "Id", "UnitNumber");
            ViewData["OwnershipTypes"] = EnumHelper.ToSelectList<OwnerType>();
            return View(ownership);
        }


        // POST: Estate/Ownership/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ownership ownership)
        {
            var currentUserId = _userService.GetCurrentUserId();
            ownership.CreatedBy = currentUserId;

            // ✅ Check ownership percentage for this unit
            var totalPercentage = _context.Ownership
                                .Where(o => o.HouseUnitId == ownership.HouseUnitId)
                                .Sum(o => o.OwnershipPercentage);

            if (totalPercentage + ownership.OwnershipPercentage > 100)
            {
                ModelState.AddModelError("OwnershipPercentage", "Total ownership cannot exceed 100%");
            }
            // ❌ Block if unit already taken
            bool unitTaken = _context.Ownership.Any(o => o.HouseUnitId == ownership.HouseUnitId);

            if (unitTaken)
            {
                ModelState.AddModelError("HouseUnitId", "This unit is already occupied and cannot be assigned again.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(ownership);
                await _context.SaveWithAuditAsync(_auditService);
                return RedirectToAction(nameof(Index), new { id = ownership.HomeownerId });
            }

            // ✅ Repopulate dropdown with only available units
            var availableUnits = _context.Units
                .Where(u => _context.Ownership
                    .Where(o => o.HouseUnitId == u.Id)
                    .Sum(o => o.OwnershipPercentage) < 100)
                .ToList();

            ViewData["HouseUnitId"] = new SelectList(availableUnits, "Id", "UnitNumber", ownership.HouseUnitId);
            ViewData["OwnershipTypes"] = EnumHelper.ToSelectList<OwnerType>();
            return View(ownership);
        }

        // GET: Estate/Ownership/Edit/ho/hu
        //[HttpGet("Estate/Ownership/Edit/{ho}/{hu}")]
        public async Task<IActionResult> Edit(int ho,int hu)
        {
            if (ho == null)
            {
                return NotFound();
            }

            var ownership = await _context.Ownership
                .Include(o => o.Homeowner)
                .Include(o => o.HouseUnit)
                .FirstOrDefaultAsync(o => o.HomeownerId == ho && o.HouseUnitId == hu);
            if (ownership == null)
            {
                return NotFound();
            }
            ViewData["HomeownerId"] = new SelectList(_context.Owners, "Id", "FullName", ownership.HomeownerId);
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "UnitNumber", ownership.HouseUnitId);
            ViewData["OwnershipTypes"] = EnumHelper.ToSelectList<OwnerType>();
            return View(ownership);
        }

        // POST: Estate/Ownership/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HomeownerId,HouseUnitId,OwnershipType,OwnershipPercentage,IsOccupant")] Ownership ownership)
        {
            var currentUserId = _userService.GetCurrentUserId();
            ownership.CreatedBy = currentUserId;
            //if (id != ownership.HomeownerId)
            //{
            //    return NotFound();
            //}
            // ❌ Prevent changing to an occupied unit
            bool unitTaken = _context.Ownership
                .Any(o => o.HouseUnitId == ownership.HouseUnitId
                       && o.HomeownerId != ownership.HomeownerId);

            if (unitTaken)
            {
                ModelState.AddModelError("HouseUnitId", "Another owner already occupies this unit.");
            }


            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ownership);

                    var onership = await _context.Ownership
                                .Include(o => o.Homeowner)
                                .FirstOrDefaultAsync(o => o.HomeownerId == ownership.HomeownerId && o.HouseUnitId == ownership.HouseUnitId);

                    if (onership == null)
                    {
                        return NotFound();
                    }

                    var resident = _context.Residents
                        .Include(o => o.HouseUnit)
                        .FirstOrDefault(r => r.NationalId == ownership.Homeowner.NationalId);

                    if (!ownership.IsOccupant)
                    {
                        if (resident != null)
                        {
                            resident.IsActive = false;
                            _context.Update(resident);
                        }
                    }
                    else
                    {
                        if (resident == null)
                        {
                            var newResident = new Resident
                            {
                                FullName = ownership.Homeowner.FullName,
                                NationalId = ownership.Homeowner.NationalId,
                                PhoneNumber = ownership.Homeowner.PhoneNumber,
                                Relationship = Relationship.Head,
                                HouseUnitId = ownership.HouseUnitId,
                                DateOfBirth = ownership.Homeowner.DateOfBirth,
                                CreatedBy=currentUserId,
                            };

                            _context.Residents.Add(newResident);                           
                        }
                    }
                    //await _context.SaveChangesAsync();
                    await _context.SaveWithAuditAsync(_auditService);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OwnershipExists(ownership.HomeownerId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index), new {id=ownership.HomeownerId});
            }
            ViewData["HomeownerId"] = new SelectList(_context.Owners, "Id", "Id", ownership.HomeownerId);
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "Id", ownership.HouseUnitId);
            return View(ownership);
        }

        // GET: Estate/Ownership/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ownership = await _context.Ownership
                .Include(o => o.Homeowner)
                .Include(o => o.HouseUnit)
                .FirstOrDefaultAsync(m => m.HomeownerId == id);
            if (ownership == null)
            {
                return NotFound();
            }

            return View(ownership);
        }

        // POST: Estate/Ownership/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ownership = await _context.Ownership.FindAsync(id);
            if (ownership != null)
            {
                _context.Ownership.Remove(ownership);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OwnershipExists(int id)
        {
            return _context.Ownership.Any(e => e.HomeownerId == id);
        }
    }
}
