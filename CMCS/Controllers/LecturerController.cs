using Microsoft.AspNetCore.Mvc;
using CMCS.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;

namespace CMCS.Controllers
{
    public class LecturerController : Controller
    {
        private readonly CMCSdbContext _context;

        public LecturerController(CMCSdbContext context)
        {
            _context = context;
        }

        // Lecturer Dashboard
        public IActionResult Dashboard()
        {
            var lecturerId = HttpContext.Session.GetInt32("UserID");
            if (lecturerId == null)
                return RedirectToAction("Index", "Account");

            var claims = _context.Claims
                                 .Where(c => c.LecturerID == lecturerId)
                                 .OrderByDescending(c => c.SubmissionDate)
                                 .ToList();

            return View(claims);
        }

        [HttpGet]
        public IActionResult CreateClaim()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateClaim(Claim claim, IFormFile SupportingDocument)
        {
            var lecturerId = HttpContext.Session.GetInt32("UserID");
            if (lecturerId == null)
                return RedirectToAction("Index", "Account");

            claim.LecturerID = lecturerId.Value;
            claim.Status = "Pending";
            claim.SubmissionDate = DateTime.Now;

            // Save claim
            _context.Claims.Add(claim);
            _context.SaveChanges();

            /*
             * Title: Upload files in ASP.NET Core
             * Author: Microsoft Learn
             * Date: 27 September 2024
             * Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads?view=aspnetcore-9.0
             */

            // Handle file upload if any
            if (SupportingDocument != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, SupportingDocument.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    SupportingDocument.CopyTo(stream);
                }

                // Save document in ClaimDocuments table
                var document = new ClaimDocument
                {
                    ClaimID = claim.ClaimID,
                    FileName = SupportingDocument.FileName,
                    FilePath = filePath
                };

                _context.ClaimDocuments.Add(document);
                _context.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        // Return list of claims
        public IActionResult ClaimStatus()
        {
            var lecturerId = HttpContext.Session.GetInt32("UserID");
            if (lecturerId == null)
                return RedirectToAction("Index", "Account");

            // Get all claims submitted by lecturer
            var claims = _context.Claims
                                 .Where(c => c.LecturerID == lecturerId)
                                 .OrderByDescending(c => c.SubmissionDate)
                                 .ToList();

            // Include claim documents if applicable
            var claimIds = claims.Select(c => c.ClaimID).ToList();
            var documents = _context.ClaimDocuments
                                    .Where(d => claimIds.Contains(d.ClaimID))
                                    .ToList();

            ViewBag.Documents = documents;

            return View(claims);
        }
    }
}
