using Microsoft.EntityFrameworkCore;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Models;
using System.Net;
using System.Net.Mail;

namespace RecruitmentManagementSystem.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        public EmailService(IConfiguration configuration, ApplicationDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        private async Task<(string SmtpServer, int SmtpPort, string SmtpUsername, string SmtpPassword, string FromEmail, string FromName, bool EnableSsl)> GetSmtpSettingsAsync()
        {
            var settings = await _context.SystemSettings.ToListAsync();
            var smtpServer = settings.FirstOrDefault(s => s.SettingKey == "SmtpServer")?.SettingValue ?? "smtp.gmail.com";
            var smtpPort = int.Parse(settings.FirstOrDefault(s => s.SettingKey == "SmtpPort")?.SettingValue ?? "587");
            var smtpUsername = settings.FirstOrDefault(s => s.SettingKey == "SmtpUsername")?.SettingValue ?? "";
            var smtpPassword = settings.FirstOrDefault(s => s.SettingKey == "SmtpPassword")?.SettingValue ?? "";
            var fromEmail = settings.FirstOrDefault(s => s.SettingKey == "FromEmail")?.SettingValue ?? "noreply@recruitment.com";
            var fromName = settings.FirstOrDefault(s => s.SettingKey == "FromName")?.SettingValue ?? "Recruitment Team";
            var enableSsl = bool.Parse(settings.FirstOrDefault(s => s.SettingKey == "EnableSsl")?.SettingValue ?? "true");
            return (smtpServer, smtpPort, smtpUsername, smtpPassword, fromEmail, fromName, enableSsl);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var (smtpServer, smtpPort, smtpUsername, smtpPassword, fromEmail, fromName, enableSsl) = await GetSmtpSettingsAsync();

            using var message = new MailMessage();
            message.From = new MailAddress(fromEmail, fromName);
            message.To.Add(toEmail);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            using var client = new SmtpClient(smtpServer, smtpPort);
            client.EnableSsl = enableSsl;
            client.UseDefaultCredentials = false;
            client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);

            try
            {
                await client.SendMailAsync(message);
            }
            catch
            {
                // Log email failure
            }
        }

        public async Task SendRegistrationEmailAsync(string toEmail, string fullName)
        {
            var subject = "Registration Successful - Recruitment Portal";
            var body = $@"
                <h2>Welcome to Recruitment Portal</h2>
                <p>Dear {fullName},</p>
                <p>Your registration has been completed successfully.</p>
                <p>You can now log in and start your assessment.</p>
                <p>Best Regards,<br/>Recruitment Team</p>";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendAssessmentResultEmailAsync(string toEmail, string fullName, string result, double percentage)
        {
            var subject = $"Assessment Result - {result}";
            var body = $@"
                <h2>Assessment Result</h2>
                <p>Dear {fullName},</p>
                <p>Your assessment has been evaluated.</p>
                <p>Result: <strong>{result}</strong></p>
                <p>Percentage: <strong>{percentage:F2}%</strong></p>
                <p>Best Regards,<br/>Recruitment Team</p>";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendInterviewInvitationEmailAsync(string toEmail, string fullName, DateTime date, TimeSpan time, string? meetingLink)
        {
            var subject = "Interview Invitation - Recruitment Portal";
            var body = $@"
                <h2>Interview Invitation</h2>
                <p>Dear {fullName},</p>
                <p>You are invited for an interview.</p>
                <p>Date: {date:dddd, MMMM dd, yyyy}</p>
                <p>Time: {time:hh\\:mm} IST</p>
                {(meetingLink != null ? $"<p>Meeting Link: <a href='{meetingLink}'>{meetingLink}</a></p>" : "")}
                <p>Best Regards,<br/>Recruitment Team</p>";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendSelectionEmailAsync(string toEmail, string fullName)
        {
            var subject = "Congratulations - You've Been Selected!";
            var body = $@"
                <h2>Congratulations!</h2>
                <p>Dear {fullName},</p>
                <p>We are pleased to inform you that you have been selected.</p>
                <p>Our HR team will contact you with further details.</p>
                <p>Best Regards,<br/>Recruitment Team</p>";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendRejectionEmailAsync(string toEmail, string fullName)
        {
            var subject = "Update on Your Application";
            var body = $@"
                <h2>Application Update</h2>
                <p>Dear {fullName},</p>
                <p>Thank you for your interest. Unfortunately, we have decided to move forward with other candidates.</p>
                <p>We wish you the best in your future endeavors.</p>
                <p>Best Regards,<br/>Recruitment Team</p>";
            await SendEmailAsync(toEmail, subject, body);
        }
    }
}
