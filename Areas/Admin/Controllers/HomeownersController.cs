using EMS.Data;
using EMS.Models.Admin;
using EMS.Models.Estate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EMS.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeownersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeownersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Display list of homeowners
        public async Task<IActionResult> Index()
        {
            var homeowners = await _context.Owners
                .Include(h => h.AppUser)
                .Include(h => h.OwnedUnits)
                .ToListAsync();

            return View(homeowners);
        }

        // GET: Create new homeowner (KYC)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Save new homeowner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Homeowner model)
        {
            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                model.CreatedBy = currentUser?.Id;

                _context.Owners.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Homeowner registered successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Edit homeowner details
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var homeowner = await _context.Owners.FindAsync(id);
            if (homeowner == null) return NotFound();
            return View(homeowner);
        }

        // POST: Update homeowner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Homeowner model)
        {
            if (ModelState.IsValid)
            {
                _context.Owners.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Homeowner details updated!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var homeowner = await _context.Owners.FindAsync(id);
            if (homeowner != null)
            {
                _context.Owners.Remove(homeowner);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Homeowner deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
