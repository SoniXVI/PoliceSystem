using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceSystem.Areas.Identity.Models;
using PoliceSystem.Data;
using PoliceSystem.Models;

[Authorize(Roles = "Admin,Officer")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReportsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Reports
    public async Task<IActionResult> Index()
    {
        // Basic metrics
        var totalCases = await _context.Cases.CountAsync();
        var openCases = await _context.Cases.CountAsync(c => c.Status == Case.CaseStatus.Open);
        var closedCases = await _context.Cases.CountAsync(c => c.Status == Case.CaseStatus.Closed);

        // Top officers by number of assigned cases
        var officers = await _userManager.GetUsersInRoleAsync("Officer");
        var officerStats = officers
            .Select(o => new
            {
                o.FullName,
                CaseCount = _context.Cases.Count(c => c.AssignedOfficerId == o.Id)
            })
            .OrderByDescending(o => o.CaseCount)
            .ToList();

        // Pass to view
        ViewBag.TotalCases = totalCases;
        ViewBag.OpenCases = openCases;
        ViewBag.ClosedCases = closedCases;
        ViewBag.OfficerStats = officerStats;

        return View();
    }
}
