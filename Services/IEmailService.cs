namespace RecruitmentManagementSystem.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendRegistrationEmailAsync(string toEmail, string fullName);
        Task SendAssessmentResultEmailAsync(string toEmail, string fullName, string result, double percentage);
        Task SendInterviewInvitationEmailAsync(string toEmail, string fullName, DateTime date, TimeSpan time, string? meetingLink);
        Task SendSelectionEmailAsync(string toEmail, string fullName);
        Task SendRejectionEmailAsync(string toEmail, string fullName);
    }
}
