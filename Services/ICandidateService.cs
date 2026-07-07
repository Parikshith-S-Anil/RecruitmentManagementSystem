using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.ViewModels;

namespace RecruitmentManagementSystem.Services
{
    public interface ICandidateService
    {
        Task<RecruitmentInfoViewModel> GetRecruitmentInfoAsync();
        Task<List<JobRoleViewModel>> GetActiveJobRolesAsync();
        Task<bool> RegisterCandidateAsync(CandidateRegisterViewModel model);
        Task<AssessmentResultViewModel> GetLatestResultAsync(string userId);
        Task SubmitFeedbackAsync(string userId, FeedbackViewModel model);
        Task<int> GetWarningCountAsync(int assessmentId);
        Task<bool> HasActiveAssessmentAsync(string userId);
        Task<int?> GetActiveAssessmentIdAsync(string userId);
        Task<Assessment?> GetLatestAssessmentAsync(string userId);
        Task<(int? assessmentId, int? jobRoleId)> GetActiveAssessmentInfoAsync(string userId);
    }
}
