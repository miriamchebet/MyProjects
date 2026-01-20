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
using static System.Reflection.Metadata.BlobBuilder;

namespace EMS.Controllers.Estate
{
    [Area("Estate")]
    public class BlocksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BlocksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Blocks
        public async Task<IActionResult> Index()
        {


            var blocks = await _context.Blocks
                    .Include(b => b.HouseUnits)
                    .ToListAsync();

            ViewBag.BlocksCount = blocks.Count;
            return View(blocks);

        }

        // GET: Blocks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var block = await _context.Blocks
                .Include(b => b.HouseUnits)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (block == null) return NotFound();

            return View(block);
        }

        // GET: Blocks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Blocks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Block block)
        {
            if (ModelState.IsValid)
            {
                _context.Add(block);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
                //return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            return View(block);
        }

        // GET: Blocks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var block = await _context.Blocks.FindAsync(id);
            if (block == null) return NotFound();

            return View(block);
        }

        // POST: Blocks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Block block)
        {
            if (id != block.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(block);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BlockExists(block.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(block);
        }

        // GET: Blocks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var block = await _context.Blocks
                .FirstOrDefaultAsync(m => m.Id == id);

            if (block == null) return NotFound();

            return View(block);
        }

        // POST: Blocks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var block = await _context.Blocks.FindAsync(id);
            if (block != null)
            {
                _context.Blocks.Remove(block);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        private bool BlockExists(int id)
        {
            return _context.Blocks.Any(e => e.Id == id);
        }
    }
}

