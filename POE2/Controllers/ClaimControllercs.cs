using ClaimApp.Data;
using LecturerClaimsApp.Hubs;
using LecturerClaimsApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace LecturerClaimsApp.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ClaimHub> _hubContext;

        public ClaimsController(ApplicationDbContext context, IHubContext<ClaimHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public IActionResult Index() => View(_context.Claims.ToList());

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Claim claim, IFormFile uploadFile)
        {
            if (uploadFile != null)
            {
                var filePath = Path.Combine("wwwroot/uploads", uploadFile.FileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await uploadFile.CopyToAsync(stream);
                claim.SupportingFilePath = "/uploads/" + uploadFile.FileName;
            }

            if (ModelState.IsValid)
            {
                _context.Add(claim);
                await _context.SaveChangesAsync();
                await _hubContext.Clients.All.SendAsync("ReceiveStatusUpdate", claim.Id, claim.Status);
                return RedirectToAction(nameof(Index));
            }

            return View(claim);
        }
    }
}
