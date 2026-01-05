using PoliceSystem.Areas.Identity.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PoliceSystem.Models
{
    public class Case
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public CaseStatus Status { get; set; } 
        public CaseType Type { get; set; }
        public string? FiledById { get; set; }
        public ApplicationUser? FiledBy { get; set; }
        public DateTime? CourtDate { get; set; }


        // Officer assignment
        public string? AssignedOfficerId { get; set; }
        public ApplicationUser? AssignedOfficer { get; set; }

        public ICollection<Suspect>? Suspects { get; set; }
        public ICollection<Evidence>? EvidenceItems { get; set; }

        public enum CaseType
        {
            Theft,
            Assault,
            Murder,
            Vandalism,
            Other
        }

        public enum CaseStatus
        {
            Open,
            InProgress,
            Closed
        }

    }
}
