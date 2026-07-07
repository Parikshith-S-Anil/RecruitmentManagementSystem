using Microsoft.AspNetCore.Identity;

namespace RecruitmentManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string? Place { get; set; }
        public string? CollegeName { get; set; }
        public string? Degree { get; set; }
        public decimal? CGPA { get; set; }
        public int? GraduationYear { get; set; }
        public string? ResumePath { get; set; }
        public string? ProfilePhotoPath { get; set; }
        public int? JobRoleId { get; set; }
        public string? AppliedPosition { get; set; }
        public string? Status { get; set; } = "Registered";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public JobRole? JobRole { get; set; }
        public CandidateProfile? CandidateProfile { get; set; }
        public Assessment? Assessment { get; set; }
        public ICollection<AssessmentResult>? AssessmentResults { get; set; }
        public ICollection<Feedback>? Feedbacks { get; set; }
        public ICollection<Interview>? Interviews { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }
}
