using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceSystem.Areas.Identity.Models;
using PoliceSystem.Data;
using PoliceSystem.Models;
using PoliceSystem.Services;
using static PoliceSystem.Models.Case;
namespace PoliceSystem.Controllers
{
    [Authorize] // Only logged-in users
    public class CasesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AuditLogService _auditLogService;

        public CasesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, AuditLogService auditLogService)
        {
            _context = context;
            _userManager = userManager;
            _auditLogService = auditLogService;
        }

        // GET: Cases
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);

            IQueryable<Case> cases = _context.Cases.Include(c => c.AssignedOfficer);

            if (roles.Contains("Officer"))
            {
                // Officers see only cases assigned to them
                cases = cases.Where(c => c.AssignedOfficerId == user.Id);
            }
            else if (roles.Contains("Citizen"))
            {
                // Citizens see only cases they filed
                cases = cases.Where(c => c.FiledById == user.Id);
            }
            // Admins see all cases (no filter)

            var caseList = await cases.OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View(caseList);
        }


        // GET: Cases/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var @case = await _context.Cases
                .Include(c => c.AssignedOfficer)
                .Include(c => c.EvidenceItems) 
                .Include(c => c.Suspects)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (@case == null) return NotFound();

            return View(@case);
        }


        [Authorize]
        public async Task<IActionResult> Create()
        {
            var officers = await _userManager.GetUsersInRoleAsync("Officer");
            ViewData["Officers"] = officers
                .Select(o => new OfficerDropdown { Id = o.Id, FullName = o.FullName })
                .ToList();

            // Pass CaseType enum for dropdown
            ViewData["CaseTypes"] = Enum.GetValues(typeof(CaseType))
                                        .Cast<CaseType>()
                                        .Select(c => new { Id = c, Name = c.ToString() })
                                        .ToList();

            return View();
        }

        // POST: Cases/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Title,Description,Type,AssignedOfficerId,CourtDate")] Case @case)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var roles = await _userManager.GetRolesAsync(user);

                @case.CreatedAt = DateTime.UtcNow;
                @case.Status = CaseStatus.Open;

                if (string.IsNullOrEmpty(@case.AssignedOfficerId))
                {
                    @case.AssignedOfficerId = await GetOfficerWithLeastCasesAsync();
                }

                if (roles.Contains("Citizen"))
                {
                    @case.FiledById = user.Id;
                }

                _context.Add(@case);
                await _context.SaveChangesAsync();
                await _auditLogService.LogAsync("Create", "Case");
                return RedirectToAction(nameof(Index));
            }

            // repopulate dropdowns
            var officers = await _userManager.GetUsersInRoleAsync("Officer");
            ViewData["Officers"] = officers.Select(o => new OfficerDropdown { Id = o.Id, FullName = o.FullName }).ToList();
            ViewData["CaseTypes"] = Enum.GetValues(typeof(CaseType)).Cast<CaseType>().Select(c => new { Id = c, Name = c.ToString() }).ToList();

            return View(@case);
        }




        // GET: Cases/Edit/5
        [Authorize(Roles = "Admin,Officer")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var @case = await _context.Cases.FindAsync(id);
            if (@case == null) return NotFound();

            var officers = await _userManager.GetUsersInRoleAsync("Officer");
            ViewData["Officers"] = officers.Select(o => new { o.Id, o.FullName }).ToList();

            return View(@case);
        }

        // POST: Cases/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Officer")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Status,AssignedOfficerId")] Case @case)
        {
            if (id != @case.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(@case);
                    await _context.SaveChangesAsync();
                    await _auditLogService.LogAsync("Edit", "Case");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CaseExists(@case.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var officers = await _userManager.GetUsersInRoleAsync("Officer");
            ViewData["Officers"] = officers.Select(o => new { o.Id, o.FullName }).ToList();
            return View(@case);
        }

        [Authorize(Roles = "Admin,Officer")]
        public async Task<IActionResult> Calendar()
        {
            var casesWithDates = await _context.Cases
                .Include(c => c.AssignedOfficer)
                .Where(c => c.CourtDate != null)
                .ToListAsync();

            return View(casesWithDates);
        }


        private bool CaseExists(int id)
        {
            return _context.Cases.Any(e => e.Id == id);
        }

        private async Task<string?> GetOfficerWithLeastCasesAsync()
        {
            // Get all users in Officer role
            var officers = await _userManager.GetUsersInRoleAsync("Officer");
            if (!officers.Any()) return null;

            // Count assigned cases for each officer
            var officerWithLeastCases = officers
                .OrderBy(o => _context.Cases.Count(c => c.AssignedOfficerId == o.Id))
                .FirstOrDefault();

            return officerWithLeastCases?.Id;
        }

    }
}
