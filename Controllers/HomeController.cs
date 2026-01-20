using EMS.Data;
using EMS.Models;
using EMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;

namespace EMS.Controllers
{

    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> IndexAsync()
        {
            var blocks = await _context.Blocks
                 .Include(b => b.HouseUnits)
                 .OrderBy(b => b.Name)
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
            ViewBag.TotalBlocks = blocks.Count;

            return View(blocks); 
        }


        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
