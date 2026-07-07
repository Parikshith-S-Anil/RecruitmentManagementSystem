namespace RecruitmentManagementSystem.Models
{
    public class QuestionBank
    {
        public int Id { get; set; }
        public string TopicName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsTechnical { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public int? JobRoleId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public JobRole? JobRole { get; set; }
        public ICollection<Question>? Questions { get; set; }
    }

    public class Question
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public int Marks { get; set; } = 1;
        public string DifficultyLevel { get; set; } = "Medium";
        public bool IsActive { get; set; } = true;
        public int QuestionBankId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public QuestionBank QuestionBank { get; set; } = null!;
        public ICollection<CandidateAnswer>? CandidateAnswers { get; set; }
    }

    public class CandidateAnswer
    {
        public int Id { get; set; }
        public int AssessmentId { get; set; }
        public int QuestionId { get; set; }
        public string? SelectedAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

        public Assessment Assessment { get; set; } = null!;
        public Question Question { get; set; } = null!;
    }
}
