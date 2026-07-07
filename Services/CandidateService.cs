using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.ViewModels;

namespace RecruitmentManagementSystem.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _env;

        public CandidateService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IEmailService emailService, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
            _env = env;
        }

        public async Task<RecruitmentInfoViewModel> GetRecruitmentInfoAsync()
        {
            var companyName = await _context.SystemSettings
                .Where(s => s.SettingKey == "CompanyName")
                .Select(s => s.SettingValue)
                .FirstOrDefaultAsync() ?? "Distinct Infotech Solutions";

            var roles = await GetActiveJobRolesAsync();

            return new RecruitmentInfoViewModel
            {
                CompanyName = companyName,
                CompanyLogo = "/uploads/logos/logo.png",
                CompanyIntroduction = "Since 2005, we have been a pioneering force in delivering innovative software solutions for the money exchange industry and financial institutions, serving 50+ clients across 13 countries.",
                CompanyOverview = "Distinct Infotech Solutions (DIS) is a trusted technology partner headquartered in the UAE, delivering cutting-edge software for remittance, compliance, loyalty, and digital solutions across the Middle East, Asia, and Africa.",
                RecruitmentProcess = "1. Register → 2. Take Assessment → 3. Interview → 4. Selection",
                AssessmentInfo = "Online assessment covering technical and aptitude questions to evaluate your skills.",
                InterviewProcessInfo = "Shortlisted candidates will be contacted for an interview with our team.",
                AssessmentGuidelines = "Ensure stable internet, do not switch tabs, and complete within the time limit.",
                AvailableRoles = roles
            };
        }

        public async Task<List<JobRoleViewModel>> GetActiveJobRolesAsync()
        {
            return await _context.JobRoles
                .Where(j => j.IsActive)
                .Select(j => new JobRoleViewModel
                {
                    Id = j.Id,
                    RoleName = j.RoleName,
                    Department = j.Department,
                    Description = j.Description,
                    ExperienceRequired = j.ExperienceRequired,
                    Duration = j.Duration,
                    PassingPercentage = j.PassingPercentage,
                    TechnicalQuestionCount = j.TechnicalQuestionCount,
                    AptitudeQuestionCount = j.AptitudeQuestionCount,
                    IsActive = j.IsActive
                }).ToListAsync();
        }

        public async Task<bool> RegisterCandidateAsync(CandidateRegisterViewModel model)
        {
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
                return false;

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                MobileNumber = model.MobileNumber,
                Place = model.Place,
                CollegeName = model.CollegeName,
                Degree = model.Degree,
                CGPA = model.CGPA,
                GraduationYear = model.GraduationYear,
                JobRoleId = model.JobRoleId,
                AppliedPosition = (await _context.JobRoles.FindAsync(model.JobRoleId))?.RoleName,
                Status = "Registered",
                CreatedAt = DateTime.UtcNow
            };

            if (model.Resume != null && model.Resume.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "resumes");
                var fileName = $"{Guid.NewGuid()}_{model.Resume.FileName}";
                var filePath = Path.Combine(uploadsDir, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await model.Resume.CopyToAsync(stream);
                user.ResumePath = $"/uploads/resumes/{fileName}";
            }

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Candidate");
                try
                {
                    await _emailService.SendRegistrationEmailAsync(user.Email, user.FullName);
                }
                catch { }
                return true;
            }

            return false;
        }

        public async Task<AssessmentResultViewModel> GetLatestResultAsync(string userId)
        {
            var result = await _context.AssessmentResults
                .Include(r => r.Candidate)
                .Include(r => r.Assessment).ThenInclude(a => a.JobRole)
                .Where(r => r.CandidateId == userId)
                .OrderByDescending(r => r.CalculatedAt)
                .FirstOrDefaultAsync();

            if (result == null) return null;

            return new AssessmentResultViewModel
            {
                CandidateName = result.Candidate?.FullName ?? "",
                Email = result.Candidate?.Email ?? "",
                RoleName = result.Assessment.JobRole?.RoleName ?? "",
                TechnicalScore = result.TechnicalScore,
                AptitudeScore = result.AptitudeScore,
                TotalScore = result.TotalScore,
                TotalQuestions = result.TotalQuestions,
                Percentage = result.Percentage,
                Result = result.Result,
                Duration = result.Assessment.Duration,
                CompletedAt = result.CalculatedAt
            };
        }

        public async Task SubmitFeedbackAsync(string userId, FeedbackViewModel model)
        {
            var user = await _context.Users.FindAsync(userId);
            var assessment = await _context.Assessments
                .Where(a => a.CandidateId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync();

            var feedback = new Feedback
            {
                CandidateId = userId,
                JobRoleId = assessment?.JobRoleId ?? user?.JobRoleId,
                Rating = model.Rating,
                Comments = model.Comments,
                Suggestions = model.Suggestions,
                CreatedAt = DateTime.UtcNow
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetWarningCountAsync(int assessmentId)
        {
            var assessment = await _context.Assessments.FindAsync(assessmentId);
            return assessment?.WarningCount ?? 0;
        }

        public async Task<bool> HasActiveAssessmentAsync(string userId)
        {
            return await _context.Assessments
                .AnyAsync(a => a.CandidateId == userId && a.Status == "InProgress" && !a.IsTerminated);
        }

        public async Task<int?> GetActiveAssessmentIdAsync(string userId)
        {
            var assessment = await _context.Assessments
                .Where(a => a.CandidateId == userId && a.Status == "InProgress" && !a.IsTerminated)
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync();
            return assessment?.Id;
        }

        public async Task<Assessment?> GetLatestAssessmentAsync(string userId)
        {
            return await _context.Assessments
                .Where(a => a.CandidateId == userId)
                .Include(a => a.JobRole)
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<(int? assessmentId, int? jobRoleId)> GetActiveAssessmentInfoAsync(string userId)
        {
            var assessment = await _context.Assessments
                .Where(a => a.CandidateId == userId && a.Status == "InProgress" && !a.IsTerminated)
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync();
            return (assessment?.Id, assessment?.JobRoleId);
        }
    }
}
