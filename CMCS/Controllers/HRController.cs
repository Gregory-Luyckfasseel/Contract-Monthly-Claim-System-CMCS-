using CMCS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCS.Controllers
{
    public class HRController : Controller
    {
        private readonly CMCSdbContext _context;

        public HRController(CMCSdbContext context)
        {
            _context = context;
        }

        // HR dashboard
        public IActionResult Dashboard()
        {
            return View();
        }

        // View all approved claims
        public IActionResult ApprovedClaims()
        {
            var claims = _context.Claims
                .Include(c => c.Lecturer)
                .Where(c => c.Status == "Approved")
                .OrderByDescending(c => c.SubmissionDate)
                .ToList();

            return View(claims);
        }


        // Generate report 
        public IActionResult ClaimReport(int id)
        {
            var claim = _context.Claims
                .Include(c => c.Lecturer)
                .FirstOrDefault(c => c.ClaimID == id);

            if (claim == null)
                return NotFound();

            return View(claim);
        }

        // Manage lecturers
        public IActionResult ManageLecturers()
        {
            var lecturers = _context.Lecturers.ToList();
            return View(lecturers);
        }

        [HttpGet]
        public IActionResult EditLecturer(int id)
        {
            var lecturer = _context.Lecturers.FirstOrDefault(l => l.LecturerID == id);

            if (lecturer == null)
                return NotFound();

            return View(lecturer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditLecturer(Lecturer lecturer)
        {
            if (!ModelState.IsValid)
                return View(lecturer);

            var existing = _context.Lecturers.FirstOrDefault(l => l.LecturerID == lecturer.LecturerID);

            if (existing == null)
                return NotFound();

            existing.FirstName = lecturer.FirstName;
            existing.LastName = lecturer.LastName;
            existing.Email = lecturer.Email;

            // update password only if changed
            existing.PasswordHash = lecturer.PasswordHash;

            _context.SaveChanges();

            return RedirectToAction("ManageLecturers");
        }


        [HttpGet]
        public IActionResult CreateUser()
        {
            return View(new Lecturer());
        }

        [HttpPost]
        public IActionResult CreateUser(Lecturer lecturer)
        {
            if (!ModelState.IsValid)
                return View(lecturer);

            _context.Lecturers.Add(lecturer);
            _context.SaveChanges();

            return RedirectToAction("ManageLecturers");
        }

    }
}
