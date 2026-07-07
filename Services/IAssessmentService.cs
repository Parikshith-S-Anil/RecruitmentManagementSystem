using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.ViewModels;

namespace RecruitmentManagementSystem.Services
{
    public interface IAssessmentService
    {
        Task<AssessmentViewModel> StartAssessmentAsync(string userId, int jobRoleId);
        Task SaveAnswerAsync(int assessmentId, int questionId, string? selectedAnswer);
        Task<AssessmentResultViewModel> SubmitAssessmentAsync(int assessmentId);
        Task<AssessmentResultViewModel> GetAssessmentResultAsync(int assessmentId);
        Task LogViolationAsync(int assessmentId, string violationType);
        Task<WarningViewModel> HandleWarningAsync(int assessmentId, string violationType);
        Task<int> GetAssessmentTimeRemainingAsync(int assessmentId);
        Task AutoSubmitExpiredAssessmentsAsync();
    }
}
