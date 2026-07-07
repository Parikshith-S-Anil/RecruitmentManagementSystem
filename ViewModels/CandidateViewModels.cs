using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace RecruitmentManagementSystem.ViewModels
{
    public class CandidateRegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; }

        [Required]
        public string Place { get; set; }

        [Required]
        [Display(Name = "College Name")]
        public string CollegeName { get; set; }

        [Required]
        public string Degree { get; set; }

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
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

    public class AssessmentViewModel
    {
        public int AssessmentId { get; set; }
        public string CandidateName { get; set; }
        public string RoleName { get; set; }
        public int Duration { get; set; }
        public int TotalQuestions { get; set; }
        public List<QuestionViewModel> Questions { get; set; }
    }

    public class QuestionViewModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string? SelectedAnswer { get; set; }
        public bool IsVisited { get; set; }
        public bool IsAnswered { get; set; }
        public int Marks { get; set; }
        public string DifficultyLevel { get; set; }
    }

    public class QuestionAnswerViewModel
    {
        public int AssessmentId { get; set; }
        public int QuestionId { get; set; }
        public string? SelectedAnswer { get; set; }
    }

    public class AssessmentResultViewModel
    {
        public string CandidateName { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public int TechnicalScore { get; set; }
        public int AptitudeScore { get; set; }
        public int TotalScore { get; set; }
        public int TotalQuestions { get; set; }
        public double Percentage { get; set; }
        public string Result { get; set; }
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
        public string CompanyName { get; set; }
        public string CompanyLogo { get; set; }
        public string CompanyIntroduction { get; set; }
        public string CompanyOverview { get; set; }
        public string RecruitmentProcess { get; set; }
        public string AssessmentInfo { get; set; }
        public string InterviewProcessInfo { get; set; }
        public string AssessmentGuidelines { get; set; }
        public List<JobRoleViewModel> AvailableRoles { get; set; }
    }

    public class JobRoleViewModel
    {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public string Department { get; set; }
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
        public string ViolationType { get; set; }
        public bool IsTerminated { get; set; }
        public string? TerminationReason { get; set; }
    }
}
