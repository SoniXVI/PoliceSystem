using PoliceSystem.Areas.Identity.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoliceSystem.Models
{
    public class AuditLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; } // PK, DB generated

        [Required]
        public string UserId { get; set; } = string.Empty; // FK to ApplicationUser

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Required]
        public string ActionType { get; set; } = string.Empty; // e.g., "Create", "Edit"

        [Required]
        public string ModelName { get; set; } = string.Empty; // e.g., "Case", "Evidence"

        [Required]
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
    }
}
