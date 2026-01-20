using EMS.Data;
using EMS.Data.Extensions;
using EMS.Models.Admin;
using EMS.Models.Estate;
using EMS.Models.ViewModels;
using EMS.Services;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    [Authorize(Roles = "Admin,Security,Resident")]

    public class VisitsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;
        private readonly IAuditService _auditService;
        private readonly IEmailService _emailService;
        private readonly ISmsService _SmsService;
        private readonly ApplicationUser? currentUser;

        public VisitsController(ApplicationDbContext context, IUserService userService, IAuditService auditService, IEmailService emailService)
        {
            _context = context;
            _userService = userService;
            _auditService = auditService;
            _emailService = emailService;
            _SmsService = _SmsService;
        }
        // GET: Estate/Visits
        public async Task<IActionResult> Index(string searchUnit)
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
                .FirstOrDefaultAsync(v=> v.Id == id);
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
              , "Id", "FullName", residentId);

            var visit = new Visit
            {
                HouseUnitId = houseUnitId ?? 0,
                VisitedResidentId = residentId
            };

            return View(visit);
        }
        [HttpGet]
        public async Task<IActionResult> GetResidentsByHouse(int houseId)
        {
            var residents = await _context.Residents
                .Where(r => r.HouseUnitId == houseId)
                .Select(r => new
                {
                    id = r.Id,
                    name = r.FullName
                })
                .ToListAsync();

            return Json(residents);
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

                // ✅ Send notifications to the visited resident
                var resident = await _context.Residents
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.Id == visit.VisitedResidentId);

                if (resident != null && resident.User != null)
                {
                    var residentEmail = resident.User.Email;
                    var residentPhone = resident.User.PhoneNumber;

                    // ✅ Send Email Notification
                    //if (!string.IsNullOrWhiteSpace(residentEmail))
                    //    if (!string.IsNullOrEmpty(residentEmail))
                    //{
                    //    await _emailService.SendEmailAsync(
                    //        residentEmail,
                    //        "Visitor Logged",
                    //       $"Dear {resident.FullName},<br/>A visitor named <b>{visit.VisitorName}" +
                    //       $"</b> has arrived to see you at {visit.TimeIn?.ToLocalTime()} " +
                    //       $"for <b>{visit.ReasonForVisit}</b>.");
                    //}

                  
                    if (!
                        
                        string.IsNullOrEmpty(residentPhone))
                    {
                        await _SmsService.SendSmsAsync(
                            residentPhone,
                           $"Visitor {visit.VisitorName} has arrived to see you for {visit.ReasonForVisit}."
);
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["HouseUnitId"] = new SelectList(_context.Units, "Id", "UnitNumber", visit.HouseUnitId);
            ViewData["VisitedResidentId"] = new SelectList(_context.Residents, "Id", "FullName", visit.VisitedResidentId);
            return View(visit);
        }


        [HttpPost]
        [Authorize(Roles ="Security")]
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
        [HttpGet]
        public IActionResult PreRegister()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Resident,Security")]
        public async Task<IActionResult> PreRegister(Visit visit)
        {
            if (!ModelState.IsValid)
                return View(visit);

            // ✅ Get the currently logged-in user
            var currentUserId = _userService.GetCurrentUserId();

            // ✅ Find the resident record for this user
            var resident = await _context.Residents
                .FirstOrDefaultAsync(r => r.User == currentUser);

            if (resident == null)
            {
                //this.SetAlert("Resident not found for current user!", AlertType.Error);
                return View(visit);
            }

            // ✅ Assign correct unit and audit data
            visit.CreatedBy = currentUserId;
            visit.HouseUnitId = resident.HouseUnitId; 
            visit.TimeIn = DateTime.Now; 
            visit.TimeIn = null;
            visit.TimeOut = null;

            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();

            this.SetAlert("Visitor pre-registered successfully!", AlertType.Success);
            return RedirectToAction("MyVisits");
        }

        private void SetAlert(string v, object error)
        {
            throw new NotImplementedException();
        }


        // GET: Estate/Visits/MyVisits
        [Authorize(Roles = "Residents")]
        [AllowAnonymous]
        public async Task<IActionResult> MyVisits()
        {
            var currentUserId = _userService.GetCurrentUserId();

            if (string.IsNullOrEmpty(currentUserId))
            {
            
                return Unauthorized();
            }

          
            var userNationalId = await _context.Users
                .Where(u => u.Id == currentUserId)
                .Select(u => u.UserName) 
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(userNationalId))
            {
                ViewBag.Message = "Your user account is missing the National ID (IDNo) link required to identify your residence.";
                return View(new List<Visit>());
            }

         
            var residentDetails = await _context.Residents
                .Where(r => r.NationalId == userNationalId && r.IsPrincipal)
                .Select(r => new { r.HouseUnitId, ResidentId = r.Id })
                .FirstOrDefaultAsync();

            if (residentDetails == null || residentDetails.HouseUnitId == 0)
            {
                //ViewBag.Message = "You are not currently linked as the Principal Resident to an active unit. Please contact administration.";
                return View(new List<Visit>());
            }

            int userUnitId = residentDetails.HouseUnitId;


            var myVisits = await _context.Visits
                .Include(v => v.HouseUnit)
                .Include(v => v.VisitedResident)
                .Where(v => v.HouseUnitId == userUnitId)
                .OrderByDescending(v => v.TimeIn)
                .ToListAsync();

            return View(myVisits);
        }


        private bool VisitExists(int id)
        {
            return _context.Visits.Any(e => e.Id == id);
        }

        private interface IVisitorNotificationService
        {
        }

        private interface ISmsService
        {
            Task SendSmsAsync(object phoneNumber, string v);
        }
    }
}
