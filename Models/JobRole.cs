namespace RecruitmentManagementSystem.Models
{
    public class JobRole
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ExperienceRequired { get; set; }
        public int Duration { get; set; } = 60;
        public int PassingPercentage { get; set; } = 50;
        public int TechnicalQuestionCount { get; set; } = 35;
        public int AptitudeQuestionCount { get; set; } = 15;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<QuestionBank>? QuestionBanks { get; set; }
        public ICollection<ApplicationUser>? Candidates { get; set; }
        public ICollection<Assessment>? Assessments { get; set; }
    }
}
