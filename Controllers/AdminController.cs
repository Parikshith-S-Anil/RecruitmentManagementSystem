using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.Services;
using RecruitmentManagementSystem.ViewModels;

namespace RecruitmentManagementSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin,Interviewer")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(IAdminService adminService, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _adminService = adminService;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var model = await _adminService.GetDashboardDataAsync();
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        public async Task<IActionResult> JobRoles()
        {
            var roles = await _adminService.GetAllJobRolesAsync();
            return View(roles);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpGet]
        public IActionResult CreateJobRole() => View(new JobRoleCreateViewModel());

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJobRole(JobRoleCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _adminService.CreateJobRoleAsync(model);
            if (result)
            {
                TempData["Success"] = "Job role created successfully!";
                return RedirectToAction("JobRoles");
            }

            ModelState.AddModelError("", "Role name already exists.");
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpGet]
        public async Task<IActionResult> EditJobRole(int id)
        {
            var model = await _adminService.GetJobRoleByIdAsync(id);
            if (model == null) return NotFound();
            return View(new JobRoleCreateViewModel
            {
                RoleName = model.RoleName,
                Department = model.Department,
                Description = model.Description,
                ExperienceRequired = model.ExperienceRequired,
                Duration = model.Duration,
                PassingPercentage = model.PassingPercentage,
                TechnicalQuestionCount = model.TechnicalQuestionCount,
                AptitudeQuestionCount = model.AptitudeQuestionCount
            });
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJobRole(int id, JobRoleCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _adminService.UpdateJobRoleAsync(id, model);
            if (result)
            {
                TempData["Success"] = "Job role updated successfully!";
                return RedirectToAction("JobRoles");
            }

            ModelState.AddModelError("", "Update failed.");
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpPost]
        public async Task<IActionResult> ToggleJobRole(int id)
        {
            await _adminService.ToggleJobRoleStatusAsync(id);
            return RedirectToAction("JobRoles");
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        public async Task<IActionResult> QuestionBanks(int? jobRoleId)
        {
            ViewBag.JobRoles = await _adminService.GetAllJobRolesAsync();
            var model = await _adminService.GetQuestionBanksAsync(jobRoleId);
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpPost]
        public async Task<IActionResult> DeleteQuestionBank(int id)
        {
            var result = await _adminService.DeleteQuestionBankAsync(id);
            if (result)
                TempData["Success"] = "Question bank deleted successfully!";
            else
                TempData["Error"] = "Question bank not found.";
            return RedirectToAction("QuestionBanks");
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpGet]
        public async Task<IActionResult> CreateQuestionBank()
        {
            ViewBag.JobRoles = await _adminService.GetAllJobRolesAsync();
            return View(new QuestionBankViewModel());
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateQuestionBank(QuestionBankViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.JobRoles = await _adminService.GetAllJobRolesAsync();
                return View(model);
            }

            await _adminService.CreateQuestionBankAsync(model);
            TempData["Success"] = "Question bank created successfully!";
            return RedirectToAction("QuestionBanks");
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpGet]
        public async Task<IActionResult> Questions(int questionBankId)
        {
            var questions = await _adminService.GetQuestionsAsync(questionBankId);
            ViewBag.QuestionBankId = questionBankId;
            return View(questions);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpGet]
        public IActionResult AddQuestion(int questionBankId)
        {
            return View(new QuestionCreateViewModel { QuestionBankId = questionBankId });
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddQuestion(QuestionCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _adminService.AddQuestionAsync(model);
            TempData["Success"] = "Question added successfully!";
            return RedirectToAction("Questions", new { questionBankId = model.QuestionBankId });
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpPost]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var result = await _adminService.DeleteQuestionAsync(id);
            if (result)
                TempData["Success"] = "Question deleted successfully!";
            else
                TempData["Error"] = "Question not found.";
            return RedirectToAction("Questions", new { questionBankId = Request.Query["questionBankId"].FirstOrDefault() });
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpPost]
        public async Task<IActionResult> DeleteQuestions([FromBody] List<int> ids)
        {
            if (ids == null || ids.Count == 0)
                return Json(new { success = false, message = "No questions selected." });

            var count = await _adminService.DeleteQuestionsAsync(ids);
            return Json(new { success = true, message = $"{count} question(s) deleted successfully!" });
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpGet]
        public IActionResult BulkUpload(int questionBankId)
        {
            return View(new BulkUploadViewModel { QuestionBankId = questionBankId });
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkUpload(BulkUploadViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _adminService.BulkUploadQuestionsAsync(model.QuestionBankId, model.ExcelFile);
            if (result)
            {
                TempData["Success"] = "Questions uploaded successfully!";
                return RedirectToAction("Questions", new { questionBankId = model.QuestionBankId });
            }

            ModelState.AddModelError("", "Upload failed.");
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,TechnicalAdmin")]
        [HttpGet]
        public async Task<IActionResult> ExportQuestionBank(int questionBankId)
        {
            var fileBytes = await _adminService.ExportQuestionBankAsync(questionBankId);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"QuestionBank_{questionBankId}.xlsx");
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        public async Task<IActionResult> Candidates(string? role, string? college, string? status, string? search)
        {
            var model = await _adminService.GetCandidatesAsync(role, college, status, search);
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpGet]
        public async Task<IActionResult> CandidateProfile(string userId)
        {
            var user = await _adminService.GetCandidateByIdAsync(userId);
            if (user == null) return NotFound();
            return View(user);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        public async Task<IActionResult> AssessmentMonitoring()
        {
            var assessments = await _adminService.GetActiveAssessmentsAsync();
            return View(assessments);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        public async Task<IActionResult> Interviews()
        {
            var model = await _adminService.GetInterviewsAsync();
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpGet]
        public async Task<IActionResult> ScheduleInterview()
        {
            var candidates = await _adminService.GetCandidatesAsync();
            var roles = await _adminService.GetAllJobRolesAsync();
            var users = await _adminService.GetUsersAsync();

            ViewBag.Candidates = candidates;
            ViewBag.Roles = roles;
            ViewBag.Interviewers = users.Where(u => u.Roles.Contains("Interviewer") || u.Roles.Contains("SuperAdmin") || u.Roles.Contains("HRAdmin")).ToList();
            return View(new InterviewScheduleViewModel());
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ScheduleInterview(InterviewScheduleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Candidates = await _adminService.GetCandidatesAsync();
                ViewBag.Roles = await _adminService.GetAllJobRolesAsync();
                ViewBag.Interviewers = (await _adminService.GetUsersAsync()).Where(u => u.Roles.Contains("Interviewer") || u.Roles.Contains("SuperAdmin") || u.Roles.Contains("HRAdmin")).ToList();
                return View(model);
            }

            var result = await _adminService.ScheduleInterviewAsync(model);
            if (result)
            {
                TempData["Success"] = "Interview scheduled successfully!";
                return RedirectToAction("Interviews");
            }

            ModelState.AddModelError("", "Failed to schedule interview.");
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,Interviewer")]
        [HttpGet]
        public async Task<IActionResult> InterviewFeedback(int interviewId)
        {
            var interviews = await _adminService.GetInterviewsAsync();
            var interview = interviews.FirstOrDefault(i => i.Id == interviewId);
            if (interview == null) return NotFound();

            return View(new InterviewFeedbackViewModel { InterviewId = interviewId });
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin,Interviewer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> InterviewFeedback(InterviewFeedbackViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            await _adminService.UpdateInterviewStatusAsync(model.InterviewId, model.Status, model.Feedback, model.Rating);
            TempData["Success"] = "Feedback submitted successfully!";
            return RedirectToAction("Interviews");
        }

        public async Task<IActionResult> RecruitmentPipeline()
        {
            var model = await _adminService.GetPipelineDataAsync();
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> UserManagement()
        {
            var model = await _adminService.GetUsersAsync();
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> EditUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var allRoles = _roleManager.Roles.ToList();

            var model = new EditUserViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                SelectedRoles = roles.ToList(),
                AvailableRoles = allRoles
            };

            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            model.AvailableRoles = _roleManager.Roles.ToList();

            if (!ModelState.IsValid) return View(model);

            var result = await _adminService.UpdateUserRolesAsync(model.UserId, model.SelectedRoles);
            if (result)
            {
                TempData["Success"] = "User roles updated successfully!";
                return RedirectToAction("UserManagement");
            }

            ModelState.AddModelError("", "Update failed.");
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            await _adminService.ToggleUserStatusAsync(userId);
            return RedirectToAction("UserManagement");
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> SystemSettings()
        {
            var model = await _adminService.GetSystemSettingsAsync();
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SystemSettings(SystemSettingViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _adminService.UpdateSystemSettingAsync(model);
            if (result)
            {
                TempData["Success"] = "Settings updated successfully!";
                return RedirectToAction("SystemSettings");
            }

            ModelState.AddModelError("", "Update failed.");
            return View(model);
        }

        public async Task<IActionResult> Feedbacks(DateTime? fromDate, DateTime? toDate, int? roleId)
        {
            var model = await _adminService.GetFeedbacksAsync(fromDate, toDate, roleId);
            return View(model);
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpGet]
        public async Task<IActionResult> SendNotification(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();
            ViewBag.UserId = userId;
            ViewBag.UserEmail = user.Email;
            return View();
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendNotification(string userId, string subject, string body)
        {
            var result = await _adminService.SendEmailNotificationAsync(userId, subject, body);
            if (result)
            {
                TempData["Success"] = "Notification sent successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to send notification.";
            }
            return RedirectToAction("Candidates");
        }

        [Authorize(Roles = "SuperAdmin,HRAdmin")]
        [HttpGet]
        public async Task<IActionResult> GenerateReport(string reportType)
        {
            var fileBytes = await _adminService.GenerateReportAsync(reportType);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{reportType}_Report.xlsx");
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> EmailTemplates()
        {
            return View();
        }
    }
}
