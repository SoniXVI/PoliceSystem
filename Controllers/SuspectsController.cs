using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoliceSystem.Data;
using PoliceSystem.Models;
using PoliceSystem.Services;

namespace PoliceSystem.Controllers
{
    [Authorize(Roles = "Officer")]
    public class SuspectsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditLogService _auditLogService;

        public SuspectsController(ApplicationDbContext context, AuditLogService auditLogService)
        {
            _context = context;
            _auditLogService = auditLogService;
        }


        public IActionResult Create(int caseId)
        {
            ViewBag.CaseId = caseId;
            return View();
        }

        // POST: Suspects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int caseId,
            string? name,
            string? knownAlias,
            string? description,
            string? lastSeenLocation)
        {
            var suspect = new Suspect
            {
                CaseId = caseId,
                Name = name,
                KnownAlias = knownAlias,
                Description = description,
                LastSeenLocation = lastSeenLocation
            };

            _context.Suspects.Add(suspect);
            await _context.SaveChangesAsync();
            await _auditLogService.LogAsync("Create", "Suspect");

            return RedirectToAction("Details", "Cases", new { id = caseId });
        }

    }

}
