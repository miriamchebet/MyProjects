using EMS.Data;
using EMS.Models.Estate;
using EMS.Models.Estate.ViewModels;
using EMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        public async Task<IActionResult> Search(string q)
        {
            var results = await _context.Units
                .Include(u => u.Residents)
                .Include(u => u.PrincipalResident)
                .Where(u =>
                    u.UnitNumber.Contains(q) ||
                    u.Block.Contains(q) ||
                    u.Residents.Any(r => r.FullName.Contains(q) || r.NationalId.Contains(q)))
                .Select(u => new UnitSearchViewModel
                {
                    HouseUnitId = u.Id,
                    UnitNumber = u.UnitNumber,
                    Block = u.Block,
                    PrincipalResidentName = u.PrincipalResident.FullName,
                    NationalId = u.PrincipalResident.NationalId,
                    OtherResidents = u.Residents
                        .Where(r => !r.IsPrincipal)
                        .Select(r => r.FullName)
                        .ToList()
                })
                .ToListAsync();

            return PartialView("_UnitSearchResults", results);
        }
    }
}
