using EMS.Data;
using EMS.Data.Extensions;
using EMS.Models.Estate;
using EMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace EMS.Areas.Security.Controllers
{
    [Area("Security")]
    [Authorize]
    public class VisitsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly IAuditService _auditService;

        public VisitsController(ApplicationDbContext context,IUserService userService,IAuditService auditService)
        {
            _context = context;
            _userService = userService;
            _auditService = auditService;
        }

        // GET: Estate/Visits
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Visits.Include(v => v.HouseUnit).Include(v => v.User).Include(v => v.VisitedResident);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Estate/Visits/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visit = await _context.Visits
                .Include(v => v.HouseUnit)
                .Include(v => v.User)
                .Include(v => v.VisitedResident)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (visit == null)
            {
                return NotFound();
            }

            return View(visit);
        }

        // GET: Estate/Visits/Create
        public IActionResult Create(int? houseUnitId, int? residentId)
        {
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "UnitNumber", houseUnitId);
            ViewData["VisitedResidentId"] = new SelectList(_context.Residents
                .Where(r => r.HouseUnitId == houseUnitId), "Id", "FullName", residentId);

            var visit = new Visit
            {
                HouseUnitId = houseUnitId ?? 0,
                VisitedResidentId = residentId
            };

            return View(visit);
        }

        // POST: Estate/Visits/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VisitorName,NationalId,PhoneNumber,VehicleRegistrationNo,ReasonForVisit,TimeIn,HouseUnitId,VisitedResidentId")] Visit visit)
        {
            var currentUserId = _userService.GetCurrentUserId();
            visit.CreatedBy = currentUserId;
            visit.TimeIn = DateTime.UtcNow;
            if (ModelState.IsValid)
            {
                _context.Add(visit);
                await _context.SaveWithAuditAsync(_auditService);
                return RedirectToAction(nameof(Index));
            }
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "UnitNumber");
            ViewData["VisitedResidentId"] = new SelectList(_context.Residents, "Id", "FullName");
            return View(visit);
        }

        // GET: Estate/Visits/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visit = await _context.Visits.FindAsync(id);
            if (visit == null)
            {
                return NotFound();
            }
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "UnitNumber", visit.HouseUnitId);            
            ViewData["VisitedResidentId"] = new SelectList(_context.Residents, "Id", "FullName", visit.VisitedResidentId);
            return View(visit);
        }
        [HttpPost]
        [Authorize(Roles ="Security")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(int id)
        {
            var visit = await _context.Visits.FindAsync(id);
            if (visit == null)
            {
                return NotFound();
            }


            if (visit.TimeOut == null)
            {
                visit.TimeOut = DateTime.Now;
                _context.Update(visit);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        // POST: Estate/Visits/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,VisitorName,NationalId,PhoneNumber,VehicleRegistrationNo,ReasonForVisit,TimeIn,TimeOut,HouseUnitId,VisitedResidentId,CreatedBy")] Visit visit)
        {
            if (id != visit.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(visit);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VisitExists(visit.Id))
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
            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "HouseNumber", visit.HouseUnitId);
            ViewData["VisitedResidentId"] = new SelectList(_context.Residents, "Id", "FullName", visit.VisitedResidentId);
            return View(visit);
        }

        // GET: Estate/Visits/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var visit = await _context.Visits
                .Include(v => v.HouseUnit)
                .Include(v => v.User)
                .Include(v => v.VisitedResident)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (visit == null)
            {
                return NotFound();
            }

            return View(visit);
        }

        // POST: Estate/Visits/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var visit = await _context.Visits.FindAsync(id);
            if (visit != null)
            {
                _context.Visits.Remove(visit);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VisitExists(int id)
        {
            return _context.Visits.Any(e => e.Id == id);
        }
    }
}
