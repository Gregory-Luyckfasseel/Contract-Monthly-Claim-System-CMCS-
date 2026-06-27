using CMCS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CMCS.Controllers
{
    public class CoordinatorController : Controller
    {
        private readonly CMCSdbContext _context;

        public CoordinatorController(CMCSdbContext context)
        {
            _context = context;
        }

        // View all pending claims
        public IActionResult VerifyClaim()
        {
            var claims = _context.Claims
                                 .Where(c => c.Status == "Pending")
                                 .Include(c => c.Lecturer)
                                 .Include(c => c.ClaimDocuments)
                                 .ToList();

            return View(claims);
        }

        // POST: Verify
        [HttpPost]
        public IActionResult Verify(int id, string approverNote)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == id);
            if (claim != null)
            {
                claim.Status = "Verified";
                claim.ApproverNotes = approverNote;
                _context.SaveChanges();
            }

            return RedirectToAction("VerifyClaim");
        }

        // POST: Reject
        [HttpPost]
        public IActionResult Reject(int id, string approverNote)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == id);
            if (claim != null)
            {
                claim.Status = "Rejected";
                claim.ApproverNotes = approverNote;
                _context.SaveChanges();
            }

            return RedirectToAction("VerifyClaim");
        }

        public IActionResult CoordinatorDashboard()
        {
            var claims = _context.Claims
                                 .Include(c => c.Lecturer)
                                 .Where(c => c.Status == "Pending" ||
                                             c.Status == "Verified" ||
                                             c.Status == "Rejected")
                                 .ToList();

            return View(claims);
        }
    }
}
