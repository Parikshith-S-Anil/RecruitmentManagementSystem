namespace RecruitmentManagementSystem.Models
{
    public class QuestionBank
    {
        public int Id { get; set; }
        public string TopicName { get; set; }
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
        public string QuestionText { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectAnswer { get; set; }
        public int Marks { get; set; } = 1;
        public string DifficultyLevel { get; set; } = "Medium";
        public bool IsActive { get; set; } = true;
        public int QuestionBankId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public QuestionBank QuestionBank { get; set; }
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

        public Assessment Assessment { get; set; }
        public Question Question { get; set; }
    }
}
