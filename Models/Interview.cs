namespace RecruitmentManagementSystem.Models
{
    public class Interview
    {
        public int Id { get; set; }
        public string CandidateId { get; set; } = string.Empty;
        public int JobRoleId { get; set; }
        public string? InterviewerId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public TimeSpan ScheduledTime { get; set; }
        public string? MeetingLink { get; set; }
        public string Status { get; set; } = "Scheduled";
        public string? Feedback { get; set; }
        public int? Rating { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ApplicationUser Candidate { get; set; } = null!;
        public ApplicationUser? Interviewer { get; set; }
        public JobRole JobRole { get; set; } = null!;
    }
}
