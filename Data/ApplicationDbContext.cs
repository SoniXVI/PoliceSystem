using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PoliceSystem.Areas.Identity.Models;
using PoliceSystem.Models;

namespace PoliceSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Case> Cases { get; set; }
        public DbSet<Evidence> EvidenceItems { get; set; } 
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Suspect> Suspects { get; set; } 
    }
}
