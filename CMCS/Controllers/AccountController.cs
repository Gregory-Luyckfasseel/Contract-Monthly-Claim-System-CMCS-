using CMCS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCS.Controllers
{
    public class AccountController : Controller
    {
        private readonly CMCSdbContext _context;

        public AccountController(CMCSdbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("Login");
        }

        [HttpPost]
        public IActionResult Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check Lecturers table
            var lecturer = _context.Lecturers
                .FirstOrDefault(l => l.Email == model.Email && l.PasswordHash == model.PasswordHash);

            if (lecturer != null)
            {
                HttpContext.Session.SetInt32("UserID", lecturer.LecturerID);
                HttpContext.Session.SetString("UserEmail", lecturer.Email);
                HttpContext.Session.SetString("UserRole", lecturer.Role);
                HttpContext.Session.SetString("UserName", lecturer.FirstName);

                return RedirectToAction("Dashboard", "Lecturer");
            }

            // Check Approvers table
            var approver = _context.Approvers
                .FirstOrDefault(a => a.Email == model.Email && a.PasswordHash == model.PasswordHash);

            if (approver != null)
            {
                HttpContext.Session.SetInt32("UserID", approver.ApproverID);
                HttpContext.Session.SetString("UserEmail", approver.Email);
                HttpContext.Session.SetString("UserRole", approver.Role);
                HttpContext.Session.SetString("UserName", approver.FirstName);

                return RedirectToAction("ApproverDashboard", "Approver");
            }

            // Check Coordinators table
            var coordinator = _context.Coordinators
                .FirstOrDefault(c => c.Email == model.Email && c.PasswordHash == model.PasswordHash);

            if (coordinator != null)
            {
                HttpContext.Session.SetInt32("UserID", coordinator.CoordinatorID);
                HttpContext.Session.SetString("UserEmail", coordinator.Email);
                HttpContext.Session.SetString("UserRole", coordinator.Role);
                HttpContext.Session.SetString("UserName", coordinator.FirstName);

                return RedirectToAction("CoordinatorDashboard", "Coordinator");
            }

            // Check HR table
            var hr = _context.HR
                .FirstOrDefault(h => h.Email == model.Email && h.PasswordHash == model.PasswordHash);

            if (hr != null)
            {
                HttpContext.Session.SetInt32("UserID", hr.HRID);
                HttpContext.Session.SetString("UserEmail", hr.Email);
                HttpContext.Session.SetString("UserRole", hr.Role);
                HttpContext.Session.SetString("UserName", hr.FirstName);

                return RedirectToAction("Dashboard", "HR");
            }

            // If no match found
            ViewBag.ErrorMessage = "Invalid email or password.";
            return View(model);
        }
    }
}
