using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PoliceSystem.Areas.Identity.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Basic profile
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        // Optional officer metadata (only set for Officer accounts)
        [MaxLength(50)]
        public string? BadgeNumber { get; set; }

        [MaxLength(50)]
        public string? Rank { get; set; }

        // Role-style flags (use roles + policies in addition to these)
        public bool IsOfficer { get; set; } = false;
        public bool IsCitizen { get; set; } = false;

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public string? Department { get; set; }
        public string? CitizenIdNumber { get; set; }


        // NOTE: keep heavy navigation properties out if you don't need them for identity-level access.
    }
}
