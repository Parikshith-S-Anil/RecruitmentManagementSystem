using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RecruitmentManagementSystem.ViewModels
{
    public class CandidateRegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required]
        public string Place { get; set; } = string.Empty;

        [Required]
        [Display(Name = "College Name")]
        public string CollegeName { get; set; } = string.Empty;

        [Required]
        public string Degree { get; set; } = string.Empty;

        [Required]
        [Range(0, 10)]
        public decimal CGPA { get; set; }

        [Required]
        [Display(Name = "Graduation Year")]
        [Range(1950, 2100, ErrorMessage = "Graduation year must be between 1950 and 2100")]
        public int GraduationYear { get; set; }

        [Display(Name = "Resume")]
        public IFormFile? Resume { get; set; }

        [Required]
        [Display(Name = "Applied Position")]
        public int JobRoleId { get; set; }
    }

    public class CandidateLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
    }

    public class AssessmentViewModel
    {
        public int AssessmentId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int TotalQuestions { get; set; }
        public List<QuestionViewModel> Questions { get; set; } = new();
    }

    public class QuestionViewModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
        public string OptionD { get; set; } = string.Empty;
        public string? SelectedAnswer { get; set; }
        public bool IsVisited { get; set; }
        public bool IsAnswered { get; set; }
        public int Marks { get; set; }
        public string DifficultyLevel { get; set; } = string.Empty;
    }

    public class QuestionAnswerViewModel
    {
        public int AssessmentId { get; set; }
        public int QuestionId { get; set; }
        public string? SelectedAnswer { get; set; }
    }

    public class AssessmentResultViewModel
    {
        public string CandidateName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public int TechnicalScore { get; set; }
        public int AptitudeScore { get; set; }
        public int TotalScore { get; set; }
        public int TotalQuestions { get; set; }
        public double Percentage { get; set; }
        public string Result { get; set; } = string.Empty;
        public int Duration { get; set; }
        public DateTime CompletedAt { get; set; }
    }

    public class FeedbackViewModel
    {
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comments { get; set; }

        public string? Suggestions { get; set; }
    }

    public class RecruitmentInfoViewModel
    {
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyLogo { get; set; } = string.Empty;
        public string CompanyIntroduction { get; set; } = string.Empty;
        public string CompanyOverview { get; set; } = string.Empty;
        public string RecruitmentProcess { get; set; } = string.Empty;
        public string AssessmentInfo { get; set; } = string.Empty;
        public string InterviewProcessInfo { get; set; } = string.Empty;
        public string AssessmentGuidelines { get; set; } = string.Empty;
        public List<JobRoleViewModel> AvailableRoles { get; set; } = new();
    }

    public class JobRoleViewModel
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ExperienceRequired { get; set; }
        public int Duration { get; set; }
        public int PassingPercentage { get; set; }
        public int TechnicalQuestionCount { get; set; }
        public int AptitudeQuestionCount { get; set; }
        public int TotalQuestions => TechnicalQuestionCount + AptitudeQuestionCount;
        public bool IsActive { get; set; }
    }

    public class WarningViewModel
    {
        public int AssessmentId { get; set; }
        public int WarningCount { get; set; }
        public string ViolationType { get; set; } = string.Empty;
        public bool IsTerminated { get; set; }
        public string? TerminationReason { get; set; }
    }
}
