using CMCS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CMCS.Controllers
{
    public class ApproverController : Controller
    {
        private readonly CMCSdbContext _context;

        public ApproverController(CMCSdbContext context)
        {
            _context = context;
        }

        // View all pending claims
        public IActionResult ApproveClaim()
        {
            var claims = _context.Claims
                .Where(c => c.Status == "Pending")
                .Include(c => c.Lecturer)
                .Include(c => c.ClaimDocuments)
                .ToList();

            return View(claims);
        }

        // POST: Approve
        [HttpPost]
        public IActionResult Approve(int id, string approverNote)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == id);
            if (claim != null)
            {
                claim.Status = "Approved";
                claim.ApproverNotes = approverNote;
                _context.SaveChanges();
            }
            return RedirectToAction("ApproveClaim");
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
            return RedirectToAction("ApproveClaim");
        }

        public IActionResult ApproverDashboard()
        {
            var claims = _context.Claims
                .Include(c => c.Lecturer)
                .Where(c => c.Status == "Pending" || c.Status == "Approved" || c.Status == "Rejected")
                .ToList();

            return View(claims);
        }
    }
}
