using PoliceSystem.Areas.Identity.Models;

namespace PoliceSystem.Models
{
    public class Evidence
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty; // Stored file name
        public string FilePath { get; set; } = string.Empty; // Path on disk
        public string UploadedById { get; set; } = string.Empty;
        public ApplicationUser? UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public string? StorageLocation { get; set; } // optional

        // Related case
        public int CaseId { get; set; }
        public Case Case { get; set; } = null!;
    }

}
