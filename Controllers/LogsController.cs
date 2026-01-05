using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliceSystem.Data;
using PoliceSystem.Models;

[Authorize(Roles = "Officer")] // only officers can see logs
public class LogsController : Controller
{
    private readonly ApplicationDbContext _context;

    public LogsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Logs
    public async Task<IActionResult> Index()
    {
        var logs = await _context.AuditLogs
            .Include(l => l.User)
            .OrderByDescending(l => l.ActionDate)
            .ToListAsync();

        return View(logs);
    }
}
