using EMS.Data;
using EMS.Models.Estate;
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
    public class OwnersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;

        public OwnersController(ApplicationDbContext context,IUserService userService)
        {
            _context = context;
            _userService = userService;
        }

        // GET: Estate/Owners
        public async Task<IActionResult> Index()
        {
            return View(await _context.Owners.ToListAsync());
        }

        // GET: Estate/Owners/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var homeowner = await _context.Owners
                .FirstOrDefaultAsync(m => m.Id == id);
            if (homeowner == null)
            {
                return NotFound();
            }

            return View(homeowner);
        }

        // GET: Estate/Owners/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Estate/Owners/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Homeowner owner)
        {
            var currentUserId = _userService.GetCurrentUserId();
            owner.CreatedBy = currentUserId;
            if (ModelState.IsValid)
            {
                _context.Add(owner);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(owner);
        }

        // GET: Estate/Owners/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var homeowner = await _context.Owners.FindAsync(id);
            if (homeowner == null)
            {
                return NotFound();
            }
            return View(homeowner);
        }

        // POST: Estate/Owners/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,NationalId,PhoneNumber,Email,OwnershipDocumentPath")] Homeowner homeowner)
        {
            if (id != homeowner.Id)
            {
                return NotFound();
            }

            var currentUserId = _userService.GetCurrentUserId();
            homeowner.CreatedBy = currentUserId;

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(homeowner);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HomeownerExists(homeowner.Id))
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
            return View(homeowner);
        }

        // GET: Estate/Owners/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var homeowner = await _context.Owners
                .FirstOrDefaultAsync(m => m.Id == id);
            if (homeowner == null)
            {
                return NotFound();
            }

            return View(homeowner);
        }

        // POST: Estate/Owners/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var homeowner = await _context.Owners.FindAsync(id);
            if (homeowner != null)
            {
                _context.Owners.Remove(homeowner);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HomeownerExists(int id)
        {
            return _context.Owners.Any(e => e.Id == id);
        }
    }
}
