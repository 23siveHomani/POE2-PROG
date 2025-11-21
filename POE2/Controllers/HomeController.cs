using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ClaimApp.Data;
using ClaimApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClaimApp.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClaimsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lecturer creates a new claim
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Claim claim, IFormFile upload)
        {
            if (upload != null && upload.Length > 0)
            {
                var filePath = Path.Combine("wwwroot/uploads", upload.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await upload.CopyToAsync(stream);
                }
                claim.FilePath = "/uploads/" + upload.FileName;
            }

            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // View all submitted claims
        public IActionResult Index()
        {
            var claims = _context.Claims.ToList();
            return View(claims);
        }

        public IActionResult Details(int id)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.Id == id);
            if (claim == null)
                return NotFound();

            return View(claim);
        }
    }
}
