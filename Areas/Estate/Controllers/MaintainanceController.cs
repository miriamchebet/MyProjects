using EMS.Areas.Estate.Services;
using EMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMS.Areas.Estate.Controllers
{
    [Area("Estate")]
    public class MaintenanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MaintenanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // RESIDENT PAGE – Form to create a request
        [Authorize(Roles = "Resident")]
        public IActionResult Create()
        {
            var email = User.Identity.Name;

            // Load resident record from DB
            var resident = _context.Residents.FirstOrDefault(r => r.CreatedBy == email);

            if (resident != null)
            {
                ViewBag.HouseUnit = resident.HouseUnitId; 
            }
            else
            {
                ViewBag.HouseUnit = "No house assigned";
            }

            return View();
        }

        // RESIDENT POSTS A REQUEST
        [HttpPost]
        [Authorize(Roles = "Resident")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string Subject, string Description, string HouseUnit)
        {
            MaintenanceStore.Requests.Add(new Dictionary<string, string>
            {
                { "Id", Guid.NewGuid().ToString() },
                { "ResidentEmail", User.Identity.Name },
                { "HouseUnit", HouseUnit },
                { "Subject", Subject },
                { "Description", Description },
                { "Date", DateTime.Now.ToString("yyyy-MM-dd HH:mm") },
                { "Status", "Pending" }
            });

            return RedirectToAction("MyRequests");
        }

        // RESIDENT – View Their Requests
        [Authorize(Roles = "Resident")]
        public IActionResult MyRequests()
        {
            var email = User.Identity.Name;

            var myRequests = MaintenanceStore.Requests
                .FindAll(r => r["ResidentEmail"] == email);

            return View(myRequests);
        }

        // ADMIN – View ALL requests
        public IActionResult AdminIndex()
        {
            return View(MaintenanceStore.Requests);
        }

        // ADMIN – Approve
        [Authorize(Roles = "Admin")]
        public IActionResult Approve(string id)
        {
            UpdateStatus(id, "Approved");
            return RedirectToAction("AdminIndex");
        }

        // ADMIN – Reject
        [Authorize(Roles = "Admin")]
        public IActionResult Reject(string id)
        {
            UpdateStatus(id, "Rejected");
            return RedirectToAction("AdminIndex");
        }

        // ADMIN – Mark Completed
        [Authorize(Roles = "Admin")]
        public IActionResult Complete(string id)
        {
            UpdateStatus(id, "Completed");
            return RedirectToAction("AdminIndex");
        }

        // Helper method
        private void UpdateStatus(string id, string status)
        {
            foreach (var r in MaintenanceStore.Requests)
            {
                if (r["Id"] == id)
                {
                    r["Status"] = status;
                    break;
                }
            }
        }
    }
}
