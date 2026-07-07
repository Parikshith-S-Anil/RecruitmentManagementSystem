using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.ViewModels;

namespace RecruitmentManagementSystem.Services
{
    public class AssessmentService : IAssessmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AssessmentService(ApplicationDbContext context, IEmailService emailService, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _emailService = emailService;
            _userManager = userManager;
        }

        public async Task<AssessmentViewModel> StartAssessmentAsync(string userId, int jobRoleId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found.");

            if (await _userManager.IsLockedOutAsync(user))
                throw new Exception("Your account has been blocked. You cannot start an assessment.");

            var jobRole = await _context.JobRoles.FindAsync(jobRoleId);
            var existingAssessment = await _context.Assessments
                .FirstOrDefaultAsync(a => a.CandidateId == userId && a.JobRoleId == jobRoleId && (a.Status == "Pending" || a.Status == "InProgress") && !a.IsTerminated);

            if (existingAssessment != null)
            {
                return await BuildAssessmentViewModel(existingAssessment);
            }

            var technicalTopics = await _context.QuestionBanks
                .Where(q => q.JobRoleId == jobRoleId && q.IsTechnical && q.IsActive)
                .SelectMany(q => q.Questions.Where(qu => qu.IsActive))
                .OrderBy(r => Guid.NewGuid())
                .Take(jobRole.TechnicalQuestionCount)
                .ToListAsync();

            var aptitudeTopics = await _context.QuestionBanks
                .Where(q => !q.IsTechnical && q.IsActive)
                .SelectMany(q => q.Questions.Where(qu => qu.IsActive))
                .OrderBy(r => Guid.NewGuid())
                .Take(jobRole.AptitudeQuestionCount)
                .ToListAsync();

            var allQuestions = technicalTopics.Concat(aptitudeTopics).OrderBy(r => Guid.NewGuid()).ToList();

            var assessment = new Assessment
            {
                CandidateId = userId,
                JobRoleId = jobRoleId,
                StartTime = DateTime.UtcNow,
                Duration = jobRole.Duration,
                Status = "InProgress",
                CreatedAt = DateTime.UtcNow
            };

            _context.Assessments.Add(assessment);
            await _context.SaveChangesAsync();

            foreach (var question in allQuestions)
            {
                _context.CandidateAnswers.Add(new CandidateAnswer
                {
                    AssessmentId = assessment.Id,
                    QuestionId = question.Id,
                    SelectedAnswer = null,
                    IsCorrect = false
                });
            }

            user.Status = "Assessment Started";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await BuildAssessmentViewModel(assessment);
        }

        private async Task<AssessmentViewModel> BuildAssessmentViewModel(Assessment assessment)
        {
            var user = await _context.Users.FindAsync(assessment.CandidateId);
            var jobRole = await _context.JobRoles.FindAsync(assessment.JobRoleId);
            var answers = await _context.CandidateAnswers
                .Where(a => a.AssessmentId == assessment.Id)
                .Include(a => a.Question)
                .ToListAsync();

            var questions = answers.Select(a => new QuestionViewModel
            {
                QuestionId = a.QuestionId,
                QuestionText = a.Question.QuestionText,
                OptionA = a.Question.OptionA,
                OptionB = a.Question.OptionB,
                OptionC = a.Question.OptionC,
                OptionD = a.Question.OptionD,
                SelectedAnswer = a.SelectedAnswer,
                IsVisited = a.SelectedAnswer != null || a.AnsweredAt != default,
                IsAnswered = a.SelectedAnswer != null
            }).ToList();

            return new AssessmentViewModel
            {
                AssessmentId = assessment.Id,
                CandidateName = user?.FullName ?? "",
                RoleName = jobRole?.RoleName ?? "",
                Duration = assessment.Duration,
                TotalQuestions = questions.Count,
                Questions = questions
            };
        }

        public async Task SaveAnswerAsync(int assessmentId, int questionId, string? selectedAnswer)
        {
            var answer = await _context.CandidateAnswers
                .FirstOrDefaultAsync(a => a.AssessmentId == assessmentId && a.QuestionId == questionId);

            if (answer != null)
            {
                answer.SelectedAnswer = selectedAnswer;
                answer.AnsweredAt = DateTime.UtcNow;

                var question = await _context.Questions.FindAsync(questionId);
                if (question != null)
                {
                    answer.IsCorrect = selectedAnswer == question.CorrectAnswer;
                }

                await _context.SaveChangesAsync();
            }
        }

        public async Task<AssessmentResultViewModel> SubmitAssessmentAsync(int assessmentId)
        {
            var assessment = await _context.Assessments
                .Include(a => a.JobRole)
                .Include(a => a.Candidate)
                .FirstOrDefaultAsync(a => a.Id == assessmentId);

            if (assessment == null)
                throw new Exception("Assessment not found");

            assessment.EndTime = DateTime.UtcNow;
            assessment.Status = "Completed";

            var answers = await _context.CandidateAnswers
                .Where(a => a.AssessmentId == assessmentId)
                .Include(a => a.Question)
                .ThenInclude(q => q.QuestionBank)
                .ToListAsync();

            var technicalScore = answers
                .Where(a => a.Question.QuestionBank.IsTechnical && a.IsCorrect)
                .Sum(a => a.Question.Marks);

            var aptitudeScore = answers
                .Where(a => !a.Question.QuestionBank.IsTechnical && a.IsCorrect)
                .Sum(a => a.Question.Marks);

            var totalScore = technicalScore + aptitudeScore;
            var totalMarks = answers.Sum(a => a.Question.Marks);
            var percentage = totalMarks > 0 ? (double)totalScore / totalMarks * 100 : 0;
            var result = percentage >= assessment.JobRole.PassingPercentage ? "Pass" : "Fail";

            var assessmentResult = new AssessmentResult
            {
                AssessmentId = assessmentId,
                CandidateId = assessment.CandidateId,
                TechnicalScore = technicalScore,
                AptitudeScore = aptitudeScore,
                TotalScore = totalScore,
                TotalQuestions = answers.Count,
                Percentage = percentage,
                Result = result,
                CalculatedAt = DateTime.UtcNow
            };

            _context.AssessmentResults.Add(assessmentResult);

            var user = assessment.Candidate;
            if (user != null)
            {
                user.Status = result == "Pass" ? "Assessment Passed" : "Assessment Completed";
                user.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            try
            {
                await _emailService.SendAssessmentResultEmailAsync(user?.Email ?? "", user?.FullName ?? "", result, percentage);
            }
            catch { }

            return new AssessmentResultViewModel
            {
                CandidateName = user?.FullName ?? "",
                Email = user?.Email ?? "",
                RoleName = assessment.JobRole?.RoleName ?? "",
                TechnicalScore = technicalScore,
                AptitudeScore = aptitudeScore,
                TotalScore = totalScore,
                TotalQuestions = answers.Count,
                Percentage = percentage,
                Result = result,
                Duration = assessment.Duration,
                CompletedAt = assessment.EndTime ?? DateTime.UtcNow
            };
        }

        public async Task<AssessmentResultViewModel> GetAssessmentResultAsync(int assessmentId)
        {
            var result = await _context.AssessmentResults
                .Include(r => r.Candidate)
                .Include(r => r.Assessment).ThenInclude(a => a.JobRole)
                .FirstOrDefaultAsync(r => r.AssessmentId == assessmentId);

            if (result == null)
                throw new Exception("Result not found");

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

        public async Task LogViolationAsync(int assessmentId, string violationType)
        {
            var assessment = await _context.Assessments.FindAsync(assessmentId);
            if (assessment == null || assessment.IsTerminated) return;

            assessment.WarningCount++;
            var violation = new Violation
            {
                AssessmentId = assessmentId,
                ViolationType = violationType,
                Description = $"Warning {assessment.WarningCount}: {violationType}",
                WarningNumber = assessment.WarningCount,
                CreatedAt = DateTime.UtcNow
            };

            _context.Violations.Add(violation);

            var settings = await _context.SystemSettings
                .FirstOrDefaultAsync(s => s.SettingKey == "WarningLimit");
            var warningLimit = settings != null ? int.Parse(settings.SettingValue) : 3;

            if (assessment.WarningCount >= warningLimit)
            {
                assessment.IsTerminated = true;
                assessment.Status = "Terminated";
                assessment.TerminationReason = $"Assessment terminated due to {warningLimit} violations: {violationType}";

                var user = await _context.Users.FindAsync(assessment.CandidateId);
                if (user != null)
                {
                    user.Status = "Assessment Terminated";
                    user.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<WarningViewModel> HandleWarningAsync(int assessmentId, string violationType)
        {
            await LogViolationAsync(assessmentId, violationType);
            var assessment = await _context.Assessments.FindAsync(assessmentId);

            return new WarningViewModel
            {
                AssessmentId = assessmentId,
                WarningCount = assessment?.WarningCount ?? 0,
                ViolationType = violationType,
                IsTerminated = assessment?.IsTerminated ?? false,
                TerminationReason = assessment?.TerminationReason
            };
        }

        public async Task<int> GetAssessmentTimeRemainingAsync(int assessmentId)
        {
            var assessment = await _context.Assessments.FindAsync(assessmentId);
            if (assessment == null) return 0;

            var elapsed = (DateTime.UtcNow - assessment.StartTime).TotalMinutes;
            var remaining = assessment.Duration - (int)elapsed;
            return Math.Max(0, remaining);
        }

        public async Task AutoSubmitExpiredAssessmentsAsync()
        {
            var expiredAssessments = await _context.Assessments
                .Where(a => a.Status == "InProgress" &&
                    EF.Functions.DateDiffMinute(a.StartTime, DateTime.UtcNow) >= a.Duration)
                .ToListAsync();

            foreach (var assessment in expiredAssessments)
            {
                await SubmitAssessmentAsync(assessment.Id);
            }
        }
    }
}
