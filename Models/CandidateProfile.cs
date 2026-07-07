namespace RecruitmentManagementSystem.Models
{
    public class CandidateProfile
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Skills { get; set; }
        public string? Experience { get; set; }
        public string? Certifications { get; set; }
        public string? LinkedInProfile { get; set; }
        public string? PortfolioUrl { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser User { get; set; } = null!;
    }
}
