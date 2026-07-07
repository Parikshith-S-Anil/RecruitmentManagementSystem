using Microsoft.AspNetCore.Http;
using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.ViewModels;

namespace RecruitmentManagementSystem.Services
{
    public interface IAdminService
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
        Task<List<JobRoleViewModel>> GetAllJobRolesAsync();
        Task<bool> CreateJobRoleAsync(JobRoleCreateViewModel model);
        Task<bool> UpdateJobRoleAsync(int id, JobRoleCreateViewModel model);
        Task<bool> DeleteJobRoleAsync(int id);
        Task<bool> ToggleJobRoleStatusAsync(int id);
        Task<JobRoleViewModel> GetJobRoleByIdAsync(int id);
        Task<List<QuestionBankViewModel>> GetQuestionBanksAsync(int? jobRoleId = null);
        Task<bool> CreateQuestionBankAsync(QuestionBankViewModel model);
        Task<bool> AddQuestionAsync(QuestionCreateViewModel model);
        Task<List<QuestionViewModel>> GetQuestionsAsync(int questionBankId);
        Task<bool> EditQuestionAsync(QuestionCreateViewModel model);
        Task<bool> DeleteQuestionAsync(int id);
        Task<int> DeleteQuestionsAsync(List<int> ids);
        Task<bool> BulkUploadQuestionsAsync(int questionBankId, IFormFile excelFile);
        Task<byte[]> ExportQuestionBankAsync(int questionBankId);
        Task<List<CandidateListViewModel>> GetCandidatesAsync(string? role = null, string? college = null, string? status = null, string? search = null);
        Task<ApplicationUser> GetCandidateByIdAsync(string userId);
        Task<List<InterviewListViewModel>> GetInterviewsAsync();
        Task<bool> ScheduleInterviewAsync(InterviewScheduleViewModel model);
        Task<bool> UpdateInterviewStatusAsync(int interviewId, string status, string? feedback = null, int? rating = null);
        Task<List<FeedbackListViewModel>> GetFeedbacksAsync(DateTime? fromDate = null, DateTime? toDate = null, int? roleId = null);
        Task<RecruitmentPipelineViewModel> GetPipelineDataAsync();
        Task<List<UserManagementViewModel>> GetUsersAsync();
        Task<bool> UpdateUserRolesAsync(string userId, List<string> roles);
        Task<bool> UpdateSystemSettingAsync(SystemSettingViewModel model);
        Task<SystemSettingViewModel> GetSystemSettingsAsync();
        Task<bool> ToggleUserStatusAsync(string userId);
        Task<bool> DeleteQuestionBankAsync(int id);
        Task<int> GetActiveAssessmentCountAsync();
        Task<List<Assessment>> GetActiveAssessmentsAsync();
        Task<bool> SendEmailNotificationAsync(string userId, string subject, string body);
        Task<byte[]> GenerateReportAsync(string reportType);
    }
}
