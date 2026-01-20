using EMS.Data;
using EMS.Models.Estate;
using EMS.Models.Estate.ViewModels;
using EMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    [Authorize(Roles = "Admin,Manager")]
    public class CommonController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly IAuditService _auditService;

        public CommonController(ApplicationDbContext context, IUserService userService, IAuditService auditService)
        {
            _context = context;
            _userService = userService;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return PartialView("_UnitSearchResults", new List<UnitSearchViewModel>());

            // Step 1: Load data with relationships from DB
            var units = await _context.Units
                .Include(u => u.Blocks)
                .Include(u => u.PrincipalResident)
                .Include(u => u.Residents)
                .ToListAsync();

            // Step 2: Filter results in memory to avoid EF translation errors
            var results = units
                .Where(u =>
                    (!string.IsNullOrEmpty(u.UnitNumber) &&
                        u.UnitNumber.Contains(q, StringComparison.OrdinalIgnoreCase)) ||

                    (u.Blocks != null &&
                        !string.IsNullOrEmpty(u.Blocks.Name) &&
                        u.Blocks.Name.Contains(q, StringComparison.OrdinalIgnoreCase)) ||

                    (u.Residents != null && u.Residents.Any(r =>
                        (!string.IsNullOrEmpty(r.FullName) && r.FullName.Contains(q, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(r.NationalId) && r.NationalId.Contains(q, StringComparison.OrdinalIgnoreCase)))
                    )
                )
                .Select(u => new UnitSearchViewModel
                {
                    HouseUnitId = u.Id,
                    UnitNumber = u.UnitNumber,
                    Block = u.Blocks?.Name ?? "N/A",
                    PrincipalResidentName = u.PrincipalResident?.FullName ?? "N/A",
                    NationalId = u.PrincipalResident?.NationalId ?? "N/A",
                    OtherResidents = u.Residents?
                        .Where(r => !r.IsPrincipal)
                        .Select(r => r.FullName)
                        .ToList() ?? new List<string>()
                })
                .Take(50) // limit to 50 results for performance
                .ToList();

            return PartialView("_UnitSearchResults", results);
        }
    }
}
