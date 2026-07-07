using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RecruitmentManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCandidates { get; set; }
        public int TotalAssessments { get; set; }
        public int TotalPassed { get; set; }
        public int TotalFailed { get; set; }
        public int InterviewsScheduled { get; set; }
        public int InterviewsCompleted { get; set; }
        public int SelectedCandidates { get; set; }
        public int ActiveJobRoles { get; set; }
        public List<MonthlyData> MonthlyRegistrations { get; set; } = new();
        public List<MonthlyData> MonthlyAssessments { get; set; } = new();
        public List<RoleDistribution> RoleDistributions { get; set; } = new();
    }

    public class MonthlyData
    {
        public string Month { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class RoleDistribution
    {
        public string RoleName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class JobRoleCreateViewModel
    {
        [Required]
        [Display(Name = "Role Name")]
        public string RoleName { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Display(Name = "Experience Required")]
        public string? ExperienceRequired { get; set; }

        [Required]
        [Range(1, 180)]
        public int Duration { get; set; } = 60;

        [Required]
        [Display(Name = "Passing Percentage")]
        [Range(1, 100)]
        public int PassingPercentage { get; set; } = 50;

        [Display(Name = "Technical Question Count")]
        [Range(0, 200)]
        public int TechnicalQuestionCount { get; set; } = 35;

        [Display(Name = "Aptitude Question Count")]
        [Range(0, 200)]
        public int AptitudeQuestionCount { get; set; } = 15;
    }

    public class QuestionBankViewModel
    {
        public int Id { get; set; }
        public string TopicName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsTechnical { get; set; }
        public int? JobRoleId { get; set; }
        public string? JobRoleName { get; set; }
        public int QuestionCount { get; set; }
        public bool IsActive { get; set; }
    }

    public class QuestionCreateViewModel
    {
        [Required]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        public string OptionA { get; set; } = string.Empty;

        [Required]
        public string OptionB { get; set; } = string.Empty;

        [Required]
        public string OptionC { get; set; } = string.Empty;

        [Required]
        public string OptionD { get; set; } = string.Empty;

        [Required]
        public string CorrectAnswer { get; set; } = string.Empty;

        [Required]
        [Range(1, 10)]
        public int Marks { get; set; } = 1;

        [Required]
        public string DifficultyLevel { get; set; } = "Medium";

        [Required]
        public int QuestionBankId { get; set; }
    }

    public class BulkUploadViewModel
    {
        [Required]
        public int QuestionBankId { get; set; }

        [Required]
        public IFormFile ExcelFile { get; set; } = null!;
    }

    public class CandidateListViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string? AppliedPosition { get; set; }
        public string? CollegeName { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool HasAssessmentResult { get; set; }
        public string? Result { get; set; }
    }

    public class InterviewScheduleViewModel
    {
        [Required]
        public string CandidateId { get; set; } = string.Empty;

        [Required]
        public int JobRoleId { get; set; }

        [Required]
        public string InterviewerId { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime ScheduledDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan ScheduledTime { get; set; }

        public string? MeetingLink { get; set; }
    }

    public class InterviewListViewModel
    {
        public int Id { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string CandidateEmail { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? InterviewerName { get; set; }
        public DateTime ScheduledDate { get; set; }
        public TimeSpan ScheduledTime { get; set; }
        public string? MeetingLink { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Feedback { get; set; }
        public int? Rating { get; set; }
    }

    public class InterviewFeedbackViewModel
    {
        public int InterviewId { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        public string? Feedback { get; set; }

        [Range(1, 5)]
        public int? Rating { get; set; }
    }

    public class UserManagementViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public List<string> Roles { get; set; } = new();
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SystemSettingViewModel
    {
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyAddress { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string SmtpServer { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
        public int WarningLimit { get; set; } = 3;
        public bool EnableSsl { get; set; } = true;
        public IFormFile? Logo { get; set; }
    }

    public class AssessmentConfigViewModel
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int TechnicalQuestionCount { get; set; }
        public int AptitudeQuestionCount { get; set; }
        public int PassingPercentage { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        public string NewPassword { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class EditUserViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public List<string> SelectedRoles { get; set; } = new();
        public List<IdentityRole> AvailableRoles { get; set; } = new();
    }

    public class RecruitmentPipelineViewModel
    {
        public int Registered { get; set; }
        public int AssessmentStarted { get; set; }
        public int AssessmentCompleted { get; set; }
        public int AssessmentPassed { get; set; }
        public int InterviewScheduled { get; set; }
        public int InterviewCompleted { get; set; }
        public int Selected { get; set; }
        public int OfferReleased { get; set; }
        public int Joined { get; set; }
    }

    public class FeedbackListViewModel
    {
        public int Id { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string? RoleName { get; set; }
        public int Rating { get; set; }
        public string? Comments { get; set; }
        public string? Suggestions { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
