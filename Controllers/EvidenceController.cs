using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceSystem.Areas.Identity.Models;
using PoliceSystem.Data;
using PoliceSystem.Models;
using PoliceSystem.Services;

namespace PoliceSystem.Controllers
{
    [Authorize]
    public class EvidenceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly AuditLogService _auditLogService;

        public EvidenceController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env, AuditLogService auditLogService)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
            _auditLogService = auditLogService;
        }

        // GET: Evidence/Index?caseId=5
        public async Task<IActionResult> Index(int caseId)
        {
            var evidence = await _context.EvidenceItems
                .Include(e => e.UploadedBy)
                .Where(e => e.CaseId == caseId)
                .ToListAsync();

            ViewBag.CaseId = caseId;
            return View(evidence);
        }

        // GET: Evidence/Upload?caseId=5
        public IActionResult Upload(int caseId)
        {
            ViewBag.CaseId = caseId;
            return View();
        }

        // POST: Evidence/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(int caseId, IFormFile file, string? storageLocation)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Please select a file to upload.");
                ViewBag.CaseId = caseId;
                return View();
            }

            var user = await _userManager.GetUserAsync(User);
            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploads, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var evidence = new Evidence
            {
                CaseId = caseId,
                FileName = file.FileName,
                FilePath = fileName,
                UploadedById = user!.Id,
                StorageLocation = storageLocation
            };

            _context.Add(evidence);
            await _context.SaveChangesAsync();
            await _auditLogService.LogAsync("Create", "Evidence");

            return RedirectToAction("Index", new { caseId });
        }

        public async Task<IActionResult> Download(int id)
        {
            var evidence = await _context.EvidenceItems.FindAsync(id);
            if (evidence == null) return NotFound();

            var filePath = Path.Combine(_env.WebRootPath, "uploads", evidence.FilePath);
            if (!System.IO.File.Exists(filePath)) return NotFound();

            return PhysicalFile(filePath, "application/octet-stream", evidence.FileName);
        }

    }

}
