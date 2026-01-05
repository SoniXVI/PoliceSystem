namespace PoliceSystem.Models
{
    public class Suspect
    {
        public int Id { get; set; }

        // Nullable fields for flexibility
        public string? Name { get; set; }
        public string? Description { get; set; }  // e.g. "Tall, scar on left cheek"
        public string? KnownAlias { get; set; }
        public string? LastSeenLocation { get; set; }

        // Link back to Case
        public int CaseId { get; set; }
        public Case Case { get; set; }
    }

}
