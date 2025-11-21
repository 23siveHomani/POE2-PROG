using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;
using LecturerClaimsApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractMonthlyClaimSystem.Controllers
{
    [Authorize(Roles = "ProgrammeCoordinator,AcademicManager")]
    public class ApprovalController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IApprovalWorkflowService _approvalService;

        public ApprovalController(ApplicationDbContext context,
            IApprovalWorkflowService approvalService)
        {
            _context = context;
            _approvalService = approvalService;
        }

        // GET: Approval/Pending
        public async Task<IActionResult> Pending()
        {
            var pendingClaims = await _context.Claims
                .Where(c => c.Status == ClaimStatus.Pending)
                .Include(c => c.Lecturer)
                .OrderBy(c => c.SubmittedDate)
                .ToListAsync();

            return View(pendingClaims);
        }

        // GET: Approval/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var claim = await _context.Claims
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim == null) return NotFound();

            return View(claim);
        }

        // POST: Approval/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            var userId = User.Identity.Name;
            var result = await _approvalService.ApproveClaim(claim, userId);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = "Claim approved successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }

            return RedirectToAction(nameof(Pending));
        }

        // POST: Approval/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string rejectionReason)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            var userId = User.Identity.Name;
            var result = await _approvalService.RejectClaim(claim, userId, rejectionReason);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = "Claim rejected successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }

            return RedirectToAction(nameof(Pending));
        }

        // GET: Approval/Approved
        public async Task<IActionResult> Approved()
        {
            var approvedClaims = await _context.Claims
                .Where(c => c.Status == ClaimStatus.Approved)
                .Include(c => c.Lecturer)
                .OrderByDescending(c => c.ApprovedDate)
                .ToListAsync();

            return View(approvedClaims);
        }
    }
}