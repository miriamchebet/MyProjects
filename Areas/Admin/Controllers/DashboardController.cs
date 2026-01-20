using EMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EMS.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {

            var blocks = await _context.Blocks
               .Include(b => b.HouseUnits)
               .ToListAsync();

            var residentCounts = await _context.Residents
        .Include(r => r.HouseUnit)
        .ThenInclude(u => u.Blocks)
        .GroupBy(r => r.HouseUnit.BlockId)
        .Select(g => new { BlockId = g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.BlockId, x => x.Count);

            var vehicleCounts = await _context.Vehicles
                .Include(v => v.HouseUnit)
                .ThenInclude(u => u.Blocks)
                .GroupBy(v => v.HouseUnit.BlockId)
                .Select(g => new { BlockId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BlockId, x => x.Count);

            ViewBag.ResidentCounts = residentCounts;
            ViewBag.VehicleCounts = vehicleCounts;

            return View(blocks);

            
        }
    }
}
