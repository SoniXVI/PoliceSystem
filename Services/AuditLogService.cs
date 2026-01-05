using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using PoliceSystem.Areas.Identity.Models;
using PoliceSystem.Data;
using PoliceSystem.Models;

namespace PoliceSystem.Services
{
    public class AuditLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditLogService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAsync(string actionType, string modelName)
        {
            var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext?.User!);

            if (user == null) return;

            var log = new AuditLog
            {
                UserId = user.Id,
                ActionType = actionType,
                ModelName = modelName,
                ActionDate = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
