using EMS.Data;
using EMS.Data.Extensions;
using EMS.Helpers;
using EMS.Models.Admin;
using EMS.Models.Estate;
using EMS.Models.ViewModels;
using EMS.Services;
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
    public class ResidentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly IAuditService _auditService;
        public ResidentsController(ApplicationDbContext context,IUserService userService,IAuditService auditService)
        {
            _context = context;
            _userService = userService;
            _auditService = auditService;
        }

        // GET: Estate/Residents
        public async Task<IActionResult> Index(int id)
        {
            var applicationDbContext = 
                _context.Residents
                .Where(x => x.HouseUnitId == id)
                .Include(r => r.HouseUnit)
                .Include(r => r.User);

            ViewData["Id"] = id;
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Estate/Residents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resident = await _context.Residents
                .Include(r => r.HouseUnit)
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resident == null)
            {
                return NotFound();
            }

            return View(resident);
        }

        // GET: Estate/Residents/Create
        public IActionResult Create(int id)
        {
            ViewData["Relationships"] = EnumHelper.ToSelectList<Relationship>();
   

            Resident resident = new Resident();
            resident.HouseUnitId = id;

            return View(resident);
        }

        // POST: Estate/Residents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,Relationship,Age,NationalId,PhoneNumber,DateOfBirth,IsActive,IsPrincipal,HouseUnitId")] Resident resident)
        {
            var currentUserId = _userService.GetCurrentUserId();
            resident.CreatedBy = currentUserId;            

            if (ModelState.IsValid)
            {
                if (!resident.IsPrincipal)
                {
                    var principal=_context.Residents.FirstOrDefault(r=>r.HouseUnitId==resident.HouseUnitId && r.IsPrincipal==true);
                    if (principal == null)
                    {
                        ModelState.AddModelError(string.Empty, "You must first register a Principal Resident before adding others.");
                        this.SetAlert("Validation Error",AlertType.Danger);
                    }
                    else
                    {
                        _context.Add(resident);
                        await _context.SaveWithAuditAsync(_auditService);
                        return RedirectToAction(nameof(Index), new { id = resident.HouseUnitId });
                    }
                }
                else
                {
                    _context.Add(resident);
                    await _context.SaveWithAuditAsync(_auditService);
                    return RedirectToAction(nameof(Index), new { id = resident.HouseUnitId });
                }
            }

            ViewData["Relationships"] = EnumHelper.ToSelectList<Relationship>();
            return View(resident);
        }

        // GET: Estate/Residents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resident = await _context.Residents.FindAsync(id);
            if (resident == null)
            {
                return NotFound();
            }
            ViewData["Relationships"] = EnumHelper.ToSelectList<Relationship>();
            return View(resident);
        }

        // POST: Estate/Residents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Relationship,Age,NationalId,PhoneNumber,DateOfBirth,IsActive,IsPrincipal,HouseUnitId,CreatedBy")] Resident resident)
        {
            if (id != resident.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(resident);
                    await _context.SaveWithAuditAsync(_auditService);
                    ///await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ResidentExists(resident.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index), new {id=resident.HouseUnitId});
            }
            ViewData["Relationships"] = EnumHelper.ToSelectList<Relationship>();
            return View(resident);
        }

        // GET: Estate/Residents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resident = await _context.Residents
                .Include(r => r.HouseUnit)
                .Include(r => r.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resident == null)
            {
                return NotFound();
            }

            return View(resident);
        }

        // POST: Estate/Residents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resident = await _context.Residents.FindAsync(id);
            if (resident != null)
            {
                _context.Residents.Remove(resident);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ResidentExists(int id)
        {
            return _context.Residents.Any(e => e.Id == id);
        }
    }
}
