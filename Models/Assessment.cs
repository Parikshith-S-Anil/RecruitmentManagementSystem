namespace RecruitmentManagementSystem.Models
{
    public class Assessment
    {
        public int Id { get; set; }
        public string CandidateId { get; set; } = string.Empty;
        public int JobRoleId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int Duration { get; set; }
        public string Status { get; set; } = "Pending";
        public int WarningCount { get; set; } = 0;
        public bool IsTerminated { get; set; } = false;
        public string? TerminationReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser Candidate { get; set; } = null!;
        public JobRole JobRole { get; set; } = null!;
        public AssessmentResult? AssessmentResult { get; set; }
        public ICollection<CandidateAnswer>? CandidateAnswers { get; set; }
        public ICollection<Violation>? Violations { get; set; }
    }

    public class AssessmentResult
    {
        public int Id { get; set; }
        public int AssessmentId { get; set; }
        public string CandidateId { get; set; } = string.Empty;
        public int TechnicalScore { get; set; }
        public int AptitudeScore { get; set; }
        public int TotalScore { get; set; }
        public int TotalQuestions { get; set; }
        public double Percentage { get; set; }
        public string Result { get; set; } = string.Empty;
        public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;

        public Assessment Assessment { get; set; } = null!;
        public ApplicationUser Candidate { get; set; } = null!;
    }

    public class Violation
    {
        public int Id { get; set; }
        public int AssessmentId { get; set; }
        public string ViolationType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int WarningNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Assessment Assessment { get; set; } = null!;
    }
}
