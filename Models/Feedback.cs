namespace RecruitmentManagementSystem.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public string CandidateId { get; set; } = string.Empty;
        public int? JobRoleId { get; set; }
        public int Rating { get; set; }
        public string? Comments { get; set; }
        public string? Suggestions { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser Candidate { get; set; } = null!;
        public JobRole? JobRole { get; set; }
    }
}
