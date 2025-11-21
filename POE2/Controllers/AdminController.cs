using ClaimApp.Data;
using LecturerClaimsApp.Hubs;
using LecturerClaimsApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace LecturerClaimsApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ClaimHub> _hubContext;

        public AdminController(ApplicationDbContext context, IHubContext<ClaimHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public IActionResult Index() =>
            View(_context.Claims.Where(c => c.Status == "Pending").ToList());

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = _context.Claims.Find(id);
            claim.Status = "Approved";
            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveStatusUpdate", id, "Approved");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var claim = _context.Claims.Find(id);
            claim.Status = "Rejected";
            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ReceiveStatusUpdate", id, "Rejected");
            return RedirectToAction(nameof(Index));
        }
    }
}
