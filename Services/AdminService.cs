using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.ViewModels;

namespace RecruitmentManagementSystem.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IWebHostEnvironment _env;
        private readonly IEmailService _emailService;

        public AdminService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IWebHostEnvironment env, IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _env = env;
            _emailService = emailService;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            var totalCandidates = await _userManager.GetUsersInRoleAsync("Candidate");
            var assessments = await _context.Assessments.ToListAsync();
            var results = await _context.AssessmentResults.ToListAsync();
            var interviews = await _context.Interviews.ToListAsync();
            var jobRoles = await _context.JobRoles.Where(j => j.IsActive).ToListAsync();

            return new DashboardViewModel
            {
                TotalCandidates = totalCandidates.Count,
                TotalAssessments = assessments.Count,
                TotalPassed = results.Count(r => r.Result == "Pass"),
                TotalFailed = results.Count(r => r.Result == "Fail"),
                InterviewsScheduled = interviews.Count(i => i.Status == "Scheduled"),
                InterviewsCompleted = interviews.Count(i => i.Status == "Completed" || i.Status == "Selected" || i.Status == "Rejected"),
                SelectedCandidates = interviews.Count(i => i.Status == "Selected"),
                ActiveJobRoles = jobRoles.Count
            };
        }

        public async Task<List<JobRoleViewModel>> GetAllJobRolesAsync()
        {
            return await _context.JobRoles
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

        public async Task<bool> CreateJobRoleAsync(JobRoleCreateViewModel model)
        {
            if (await _context.JobRoles.AnyAsync(j => j.RoleName == model.RoleName))
                return false;

            var jobRole = new JobRole
            {
                RoleName = model.RoleName,
                Department = model.Department,
                Description = model.Description,
                ExperienceRequired = model.ExperienceRequired,
                Duration = model.Duration,
                PassingPercentage = model.PassingPercentage,
                TechnicalQuestionCount = model.TechnicalQuestionCount,
                AptitudeQuestionCount = model.AptitudeQuestionCount,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.JobRoles.Add(jobRole);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateJobRoleAsync(int id, JobRoleCreateViewModel model)
        {
            var jobRole = await _context.JobRoles.FindAsync(id);
            if (jobRole == null) return false;

            jobRole.RoleName = model.RoleName;
            jobRole.Department = model.Department;
            jobRole.Description = model.Description;
            jobRole.ExperienceRequired = model.ExperienceRequired;
            jobRole.Duration = model.Duration;
            jobRole.PassingPercentage = model.PassingPercentage;
            jobRole.TechnicalQuestionCount = model.TechnicalQuestionCount;
            jobRole.AptitudeQuestionCount = model.AptitudeQuestionCount;
            jobRole.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteJobRoleAsync(int id)
        {
            var jobRole = await _context.JobRoles.FindAsync(id);
            if (jobRole == null) return false;

            _context.JobRoles.Remove(jobRole);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleJobRoleStatusAsync(int id)
        {
            var jobRole = await _context.JobRoles.FindAsync(id);
            if (jobRole == null) return false;

            jobRole.IsActive = !jobRole.IsActive;
            jobRole.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<JobRoleViewModel> GetJobRoleByIdAsync(int id)
        {
            var j = await _context.JobRoles.FindAsync(id);
            if (j == null) return null;
            return new JobRoleViewModel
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
            };
        }

        public async Task<List<QuestionBankViewModel>> GetQuestionBanksAsync(int? jobRoleId = null)
        {
            var query = _context.QuestionBanks.Include(q => q.Questions).AsQueryable();
            if (jobRoleId.HasValue)
                query = query.Where(q => q.JobRoleId == jobRoleId);

            return await query.Select(q => new QuestionBankViewModel
            {
                Id = q.Id,
                TopicName = q.TopicName,
                Description = q.Description,
                IsTechnical = q.IsTechnical,
                JobRoleId = q.JobRoleId,
                JobRoleName = q.JobRole.RoleName,
                QuestionCount = q.Questions.Count,
                IsActive = q.IsActive
            }).ToListAsync();
        }

        public async Task<bool> CreateQuestionBankAsync(QuestionBankViewModel model)
        {
            var questionBank = new QuestionBank
            {
                TopicName = model.TopicName,
                Description = model.Description,
                IsTechnical = model.IsTechnical,
                JobRoleId = model.JobRoleId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.QuestionBanks.Add(questionBank);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteQuestionBankAsync(int id)
        {
            var questionBank = await _context.QuestionBanks
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.Id == id);
            if (questionBank == null) return false;

            _context.Questions.RemoveRange(questionBank.Questions);
            _context.QuestionBanks.Remove(questionBank);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddQuestionAsync(QuestionCreateViewModel model)
        {
            var question = new Question
            {
                QuestionText = model.QuestionText,
                OptionA = model.OptionA,
                OptionB = model.OptionB,
                OptionC = model.OptionC,
                OptionD = model.OptionD,
                CorrectAnswer = model.CorrectAnswer,
                Marks = model.Marks,
                DifficultyLevel = model.DifficultyLevel,
                IsActive = true,
                QuestionBankId = model.QuestionBankId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<QuestionViewModel>> GetQuestionsAsync(int questionBankId)
        {
            return await _context.Questions
                .Where(q => q.QuestionBankId == questionBankId)
                .Select(q => new QuestionViewModel
                {
                    QuestionId = q.Id,
                    QuestionText = q.QuestionText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    SelectedAnswer = q.CorrectAnswer,
                    Marks = q.Marks,
                    DifficultyLevel = q.DifficultyLevel
                }).ToListAsync();
        }

        public async Task<bool> EditQuestionAsync(QuestionCreateViewModel model)
        {
            var question = await _context.Questions.FindAsync(model.QuestionBankId);
            if (question == null) return false;

            question.QuestionText = model.QuestionText;
            question.OptionA = model.OptionA;
            question.OptionB = model.OptionB;
            question.OptionC = model.OptionC;
            question.OptionD = model.OptionD;
            question.CorrectAnswer = model.CorrectAnswer;
            question.Marks = model.Marks;
            question.DifficultyLevel = model.DifficultyLevel;
            question.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteQuestionAsync(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null) return false;

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> DeleteQuestionsAsync(List<int> ids)
        {
            var questions = await _context.Questions.Where(q => ids.Contains(q.Id)).ToListAsync();
            if (questions.Count == 0) return 0;

            _context.Questions.RemoveRange(questions);
            await _context.SaveChangesAsync();
            return questions.Count;
        }

        public async Task<bool> BulkUploadQuestionsAsync(int questionBankId, IFormFile excelFile)
        {
            if (excelFile == null || excelFile.Length == 0) return false;

            ExcelPackage.License.SetNonCommercialOrganization("RecruitmentManagementSystem");

            using var stream = new MemoryStream();
            await excelFile.CopyToAsync(stream);
            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets[0];
            var rowCount = worksheet.Dimension.Rows;

            for (int row = 2; row <= rowCount; row++)
            {
                var question = new Question
                {
                    QuestionText = worksheet.Cells[row, 1].Text,
                    OptionA = worksheet.Cells[row, 2].Text,
                    OptionB = worksheet.Cells[row, 3].Text,
                    OptionC = worksheet.Cells[row, 4].Text,
                    OptionD = worksheet.Cells[row, 5].Text,
                    CorrectAnswer = worksheet.Cells[row, 6].Text,
                    Marks = int.TryParse(worksheet.Cells[row, 7].Text, out var marks) ? marks : 1,
                    DifficultyLevel = worksheet.Cells[row, 8].Text ?? "Medium",
                    IsActive = true,
                    QuestionBankId = questionBankId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Questions.Add(question);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<byte[]> ExportQuestionBankAsync(int questionBankId)
        {
            ExcelPackage.License.SetNonCommercialOrganization("RecruitmentManagementSystem");
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Questions");
            worksheet.Cells[1, 1].Value = "Question";
            worksheet.Cells[1, 2].Value = "Option A";
            worksheet.Cells[1, 3].Value = "Option B";
            worksheet.Cells[1, 4].Value = "Option C";
            worksheet.Cells[1, 5].Value = "Option D";
            worksheet.Cells[1, 6].Value = "Answer";
            worksheet.Cells[1, 7].Value = "Marks";
            worksheet.Cells[1, 8].Value = "Difficulty";

            var questions = await _context.Questions
                .Where(q => q.QuestionBankId == questionBankId)
                .ToListAsync();

            int row = 2;
            foreach (var q in questions)
            {
                worksheet.Cells[row, 1].Value = q.QuestionText;
                worksheet.Cells[row, 2].Value = q.OptionA;
                worksheet.Cells[row, 3].Value = q.OptionB;
                worksheet.Cells[row, 4].Value = q.OptionC;
                worksheet.Cells[row, 5].Value = q.OptionD;
                worksheet.Cells[row, 6].Value = q.CorrectAnswer;
                worksheet.Cells[row, 7].Value = q.Marks;
                worksheet.Cells[row, 8].Value = q.DifficultyLevel;
                row++;
            }

            return await package.GetAsByteArrayAsync();
        }

        public async Task<List<CandidateListViewModel>> GetCandidatesAsync(string? role = null, string? college = null, string? status = null, string? search = null)
        {
            var users = await _userManager.GetUsersInRoleAsync("Candidate");
            var query = users.AsQueryable();

            if (!string.IsNullOrEmpty(role))
                query = query.Where(u => u.AppliedPosition == role);
            if (!string.IsNullOrEmpty(college))
                query = query.Where(u => u.CollegeName == college);
            if (!string.IsNullOrEmpty(status))
                query = query.Where(u => u.Status == status);
            if (!string.IsNullOrEmpty(search))
                query = query.Where(u => u.FullName.Contains(search) || u.Email.Contains(search) || u.MobileNumber.Contains(search));

            var result = new List<CandidateListViewModel>();
            foreach (var user in query)
            {
                var hasResult = await _context.AssessmentResults.AnyAsync(r => r.CandidateId == user.Id);
                var latestResult = await _context.AssessmentResults
                    .Where(r => r.CandidateId == user.Id)
                    .OrderByDescending(r => r.CalculatedAt)
                    .FirstOrDefaultAsync();

                result.Add(new CandidateListViewModel
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    MobileNumber = user.MobileNumber,
                    AppliedPosition = user.AppliedPosition,
                    CollegeName = user.CollegeName,
                    Status = user.Status ?? "Registered",
                    CreatedAt = user.CreatedAt,
                    HasAssessmentResult = hasResult,
                    Result = latestResult?.Result
                });
            }

            return result.OrderByDescending(c => c.CreatedAt).ToList();
        }

        public async Task<ApplicationUser> GetCandidateByIdAsync(string userId)
        {
            return await _context.Users
                .Include(u => u.JobRole)
                .Include(u => u.AssessmentResults)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<List<InterviewListViewModel>> GetInterviewsAsync()
        {
            return await _context.Interviews
                .Include(i => i.Candidate)
                .Include(i => i.Interviewer)
                .Include(i => i.JobRole)
                .Select(i => new InterviewListViewModel
                {
                    Id = i.Id,
                    CandidateName = i.Candidate.FullName,
                    CandidateEmail = i.Candidate.Email,
                    RoleName = i.JobRole.RoleName,
                    InterviewerName = i.Interviewer.FullName,
                    ScheduledDate = i.ScheduledDate,
                    ScheduledTime = i.ScheduledTime,
                    MeetingLink = i.MeetingLink,
                    Status = i.Status,
                    Feedback = i.Feedback,
                    Rating = i.Rating
                }).ToListAsync();
        }

        public async Task<bool> ScheduleInterviewAsync(InterviewScheduleViewModel model)
        {
            var interview = new Interview
            {
                CandidateId = model.CandidateId,
                JobRoleId = model.JobRoleId,
                InterviewerId = model.InterviewerId,
                ScheduledDate = model.ScheduledDate,
                ScheduledTime = model.ScheduledTime,
                MeetingLink = model.MeetingLink,
                Status = "Scheduled",
                CreatedAt = DateTime.UtcNow
            };

            _context.Interviews.Add(interview);

            var user = await _context.Users.FindAsync(model.CandidateId);
            if (user != null)
            {
                user.Status = "Interview Scheduled";
                user.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            try
            {
                if (user != null)
                    await new EmailService(new ConfigurationBuilder().Build(), _context)
                        .SendInterviewInvitationEmailAsync(user.Email, user.FullName, model.ScheduledDate, model.ScheduledTime, model.MeetingLink);
            }
            catch { }

            return true;
        }

        public async Task<bool> UpdateInterviewStatusAsync(int interviewId, string status, string? feedback = null, int? rating = null)
        {
            var interview = await _context.Interviews
                .Include(i => i.Candidate)
                .FirstOrDefaultAsync(i => i.Id == interviewId);

            if (interview == null) return false;

            interview.Status = status;
            interview.Feedback = feedback;
            interview.Rating = rating;
            interview.UpdatedAt = DateTime.UtcNow;

            if (interview.Candidate != null)
            {
                interview.Candidate.Status = status switch
                {
                    "Selected" => "Selected",
                    "Rejected" => "Rejected",
                    "Completed" => "Interview Completed",
                    "Hold" => "Hold",
                    _ => interview.Candidate.Status
                };
                interview.Candidate.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            try
            {
                if (interview.Candidate != null)
                {
                    if (status == "Selected")
                        await _emailService.SendSelectionEmailAsync(interview.Candidate.Email, interview.Candidate.FullName);
                    else if (status == "Rejected")
                        await _emailService.SendRejectionEmailAsync(interview.Candidate.Email, interview.Candidate.FullName);
                }
            }
            catch { }

            return true;
        }

        public async Task<List<FeedbackListViewModel>> GetFeedbacksAsync(DateTime? fromDate = null, DateTime? toDate = null, int? roleId = null)
        {
            var query = _context.Feedbacks
                .Include(f => f.Candidate)
                .Include(f => f.JobRole)
                .AsQueryable();

            if (fromDate.HasValue) query = query.Where(f => f.CreatedAt >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(f => f.CreatedAt <= toDate.Value);
            if (roleId.HasValue) query = query.Where(f => f.JobRoleId == roleId);

            return await query.Select(f => new FeedbackListViewModel
            {
                Id = f.Id,
                CandidateName = f.Candidate.FullName,
                RoleName = f.JobRole.RoleName,
                Rating = f.Rating,
                Comments = f.Comments,
                Suggestions = f.Suggestions,
                CreatedAt = f.CreatedAt
            }).ToListAsync();
        }

        public async Task<RecruitmentPipelineViewModel> GetPipelineDataAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("Candidate");
            return new RecruitmentPipelineViewModel
            {
                Registered = users.Count(u => u.Status == "Registered"),
                AssessmentStarted = users.Count(u => u.Status == "Assessment Started"),
                AssessmentCompleted = users.Count(u => u.Status == "Assessment Completed" || u.Status == "Assessment Passed"),
                AssessmentPassed = users.Count(u => u.Status == "Assessment Passed"),
                InterviewScheduled = users.Count(u => u.Status == "Interview Scheduled"),
                InterviewCompleted = users.Count(u => u.Status == "Interview Completed"),
                Selected = users.Count(u => u.Status == "Selected"),
                OfferReleased = users.Count(u => u.Status == "Offer Released"),
                Joined = users.Count(u => u.Status == "Joined")
            };
        }

        public async Task<List<UserManagementViewModel>> GetUsersAsync()
        {
            var users = _context.Users.ToList();
            var result = new List<UserManagementViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new UserManagementViewModel
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Roles = roles.ToList(),
                    IsActive = user.LockoutEnabled,
                    CreatedAt = user.CreatedAt
                });
            }

            return result;
        }

        public async Task<bool> UpdateUserRolesAsync(string userId, List<string> roles)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRolesAsync(user, roles);

            return true;
        }

        public async Task<bool> UpdateSystemSettingAsync(SystemSettingViewModel model)
        {
            var settings = new Dictionary<string, string>
            {
                ["CompanyName"] = model.CompanyName,
                ["CompanyAddress"] = model.CompanyAddress,
                ["ContactEmail"] = model.ContactEmail,
                ["ContactPhone"] = model.ContactPhone,
                ["SmtpServer"] = model.SmtpServer,
                ["SmtpPort"] = model.SmtpPort.ToString(),
                ["SmtpUsername"] = model.SmtpUsername,
                ["SmtpPassword"] = model.SmtpPassword,
                ["FromEmail"] = model.FromEmail,
                ["FromName"] = model.FromName,
                ["WarningLimit"] = model.WarningLimit.ToString(),
                ["EnableSsl"] = model.EnableSsl.ToString()
            };

            foreach (var kvp in settings)
            {
                var existing = await _context.SystemSettings
                    .FirstOrDefaultAsync(s => s.SettingKey == kvp.Key);
                if (existing != null)
                {
                    existing.SettingValue = kvp.Value;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    _context.SystemSettings.Add(new SystemSetting
                    {
                        SettingKey = kvp.Key,
                        SettingValue = kvp.Value,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }

            if (model.Logo != null && model.Logo.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "logos");
                var filePath = Path.Combine(uploadsDir, "logo.png");
                using var stream = new FileStream(filePath, FileMode.Create);
                await model.Logo.CopyToAsync(stream);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<SystemSettingViewModel> GetSystemSettingsAsync()
        {
            var settings = await _context.SystemSettings.ToListAsync();
            return new SystemSettingViewModel
            {
                CompanyName = settings.FirstOrDefault(s => s.SettingKey == "CompanyName")?.SettingValue ?? "",
                CompanyAddress = settings.FirstOrDefault(s => s.SettingKey == "CompanyAddress")?.SettingValue ?? "",
                ContactEmail = settings.FirstOrDefault(s => s.SettingKey == "ContactEmail")?.SettingValue ?? "",
                ContactPhone = settings.FirstOrDefault(s => s.SettingKey == "ContactPhone")?.SettingValue ?? "",
                SmtpServer = settings.FirstOrDefault(s => s.SettingKey == "SmtpServer")?.SettingValue ?? "smtp.gmail.com",
                SmtpPort = int.Parse(settings.FirstOrDefault(s => s.SettingKey == "SmtpPort")?.SettingValue ?? "587"),
                SmtpUsername = settings.FirstOrDefault(s => s.SettingKey == "SmtpUsername")?.SettingValue ?? "",
                SmtpPassword = settings.FirstOrDefault(s => s.SettingKey == "SmtpPassword")?.SettingValue ?? "",
                FromEmail = settings.FirstOrDefault(s => s.SettingKey == "FromEmail")?.SettingValue ?? "",
                FromName = settings.FirstOrDefault(s => s.SettingKey == "FromName")?.SettingValue ?? "",
                WarningLimit = int.Parse(settings.FirstOrDefault(s => s.SettingKey == "WarningLimit")?.SettingValue ?? "3"),
                EnableSsl = bool.Parse(settings.FirstOrDefault(s => s.SettingKey == "EnableSsl")?.SettingValue ?? "true")
            };
        }

        public async Task<bool> ToggleUserStatusAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            user.LockoutEnabled = !user.LockoutEnabled;
            if (user.LockoutEnabled)
            {
                user.LockoutEnd = DateTime.UtcNow.AddYears(100);
            }
            else
            {
                user.LockoutEnd = null;
            }

            await _userManager.UpdateAsync(user);
            return true;
        }

        public async Task<int> GetActiveAssessmentCountAsync()
        {
            return await _context.Assessments.CountAsync(a => a.Status == "InProgress" && !a.IsTerminated);
        }

        public async Task<List<Assessment>> GetActiveAssessmentsAsync()
        {
            return await _context.Assessments
                .Where(a => a.Status == "InProgress" && !a.IsTerminated)
                .Include(a => a.Candidate)
                .Include(a => a.JobRole)
                .OrderByDescending(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<bool> SendEmailNotificationAsync(string userId, string subject, string body)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            try
            {
                await _emailService.SendEmailAsync(user.Email, subject, body);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<byte[]> GenerateReportAsync(string reportType)
        {
            ExcelPackage.License.SetNonCommercialOrganization("RecruitmentManagementSystem");
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add(reportType);

            switch (reportType)
            {
                case "Candidates":
                    worksheet.Cells[1, 1].Value = "Name";
                    worksheet.Cells[1, 2].Value = "Email";
                    worksheet.Cells[1, 3].Value = "Phone";
                    worksheet.Cells[1, 4].Value = "Position";
                    worksheet.Cells[1, 5].Value = "Status";
                    var candidates = await GetCandidatesAsync();
                    int row = 2;
                    foreach (var c in candidates)
                    {
                        worksheet.Cells[row, 1].Value = c.FullName;
                        worksheet.Cells[row, 2].Value = c.Email;
                        worksheet.Cells[row, 3].Value = c.MobileNumber;
                        worksheet.Cells[row, 4].Value = c.AppliedPosition;
                        worksheet.Cells[row, 5].Value = c.Status;
                        row++;
                    }
                    break;

                case "Results":
                    worksheet.Cells[1, 1].Value = "Name";
                    worksheet.Cells[1, 2].Value = "Role";
                    worksheet.Cells[1, 3].Value = "Score";
                    worksheet.Cells[1, 4].Value = "Percentage";
                    worksheet.Cells[1, 5].Value = "Result";
                    var results = await _context.AssessmentResults
                        .Include(r => r.Candidate)
                        .Include(r => r.Assessment).ThenInclude(a => a.JobRole)
                        .ToListAsync();
                    int rrow = 2;
                    foreach (var r in results)
                    {
                        worksheet.Cells[rrow, 1].Value = r.Candidate?.FullName;
                        worksheet.Cells[rrow, 2].Value = r.Assessment.JobRole?.RoleName;
                        worksheet.Cells[rrow, 3].Value = r.TotalScore;
                        worksheet.Cells[rrow, 4].Value = $"{r.Percentage:F2}%";
                        worksheet.Cells[rrow, 5].Value = r.Result;
                        rrow++;
                    }
                    break;
            }

            return await package.GetAsByteArrayAsync();
        }
    }
}
