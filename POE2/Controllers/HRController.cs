using ContractMonthlyClaimSystem.Data;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;
using LecturerClaimsApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractMonthlyClaimSystem.Controllers
{
    [Authorize(Roles = "HR")]
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IReportService _reportService;
        private readonly IUserService _userService;

        public HRController(ApplicationDbContext context,
            IReportService reportService,
            IUserService userService)
        {
            _context = context;
            _reportService = reportService;
            _userService = userService;
        }

        // GET: HR/Claims
        public async Task<IActionResult> Claims()
        {
            var claims = await _context.Claims
                .Include(c => c.Lecturer)
                .OrderByDescending(c => c.SubmittedDate)
                .ToListAsync();

            return View(claims);
        }

        // GET: HR/GenerateInvoice/5
        public async Task<IActionResult> GenerateInvoice(int id)
        {
            var claim = await _context.Claims
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim == null) return NotFound();

            var invoice = await _reportService.GenerateInvoice(claim);

            return File(invoice.Content, invoice.ContentType, invoice.FileName);
        }

        // GET: HR/GenerateMonthlyReport
        public async Task<IActionResult> GenerateMonthlyReport(int month, int year)
        {
            var report = await _reportService.GenerateMonthlyReport(month, year);
            return File(report.Content, report.ContentType, report.FileName);
        }

        // GET: HR/Lecturers
        public async Task<IActionResult> Lecturers()
        {
            var lecturers = await _userService.GetAllLecturersAsync();
            return View(lecturers);
        }

        // GET: HR/EditLecturer/5
        public async Task<IActionResult> EditLecturer(string id)
        {
            if (id == null) return NotFound();

            var lecturer = await _userService.GetLecturerByIdAsync(id);
            if (lecturer == null) return NotFound();

            return View(lecturer);
        }

        // POST: HR/EditLecturer/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditLecturer(string id, ApplicationUser model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var result = await _userService.UpdateLecturerAsync(model);
                if (result.IsSuccess)
                {
                    TempData["SuccessMessage"] = "Lecturer updated successfully!";
                    return RedirectToAction(nameof(Lecturers));
                }
                TempData["ErrorMessage"] = result.ErrorMessage;
            }
            return View(model);
        }
    }
}