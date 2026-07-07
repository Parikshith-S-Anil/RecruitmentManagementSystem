using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.Services;
using RecruitmentManagementSystem.ViewModels;

namespace RecruitmentManagementSystem.Controllers
{
    public class CandidateController : Controller
    {
        private readonly ICandidateService _candidateService;
        private readonly IAssessmentService _assessmentService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public CandidateController(ICandidateService candidateService, IAssessmentService assessmentService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _candidateService = candidateService;
            _assessmentService = assessmentService;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await _candidateService.GetRecruitmentInfoAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Register(int? roleId)
        {
            ViewBag.JobRoles = await _candidateService.GetActiveJobRolesAsync();
            var model = new CandidateRegisterViewModel();
            if (roleId.HasValue)
                model.JobRoleId = roleId.Value;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(CandidateRegisterViewModel model)
        {
            ViewBag.JobRoles = await _candidateService.GetActiveJobRolesAsync();
            if (!ModelState.IsValid) return View(model);

            var result = await _candidateService.RegisterCandidateAsync(model);
            if (result)
            {
                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login", "Account");
            }

            ModelState.AddModelError("", "Registration failed. Email may already exist.");
            return View(model);
        }

        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public async Task<IActionResult> Portal()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            if (await _userManager.IsLockedOutAsync(user))
            {
                await _signInManager.SignOutAsync();
                TempData["Error"] = "Your account has been blocked. Please contact an administrator.";
                return RedirectToAction("Login", "Account");
            }

            ViewBag.UserName = user.FullName;
            ViewBag.HasActiveAssessment = await _candidateService.HasActiveAssessmentAsync(user.Id);

            var activeInfo = await _candidateService.GetActiveAssessmentInfoAsync(user.Id);
            ViewBag.ActiveAssessmentId = activeInfo.assessmentId;
            ViewBag.ActiveJobRoleId = activeInfo.jobRoleId;

            var latestAssessment = await _candidateService.GetLatestAssessmentAsync(user.Id);
            ViewBag.LatestAssessment = latestAssessment;

            var allRoles = await _candidateService.GetActiveJobRolesAsync();
            if (user.JobRoleId.HasValue && user.JobRoleId.Value > 0)
            {
                allRoles = allRoles.Where(r => r.Id == user.JobRoleId.Value).ToList();
            }
            ViewBag.AvailableRoles = allRoles;

            var latestResult = await _candidateService.GetLatestResultAsync(user.Id);
            return View(latestResult);
        }

        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public async Task<IActionResult> StartAssessment(int roleId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            if (await _userManager.IsLockedOutAsync(user))
            {
                await _signInManager.SignOutAsync();
                TempData["Error"] = "Your account has been blocked. Please contact an administrator.";
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var model = await _assessmentService.StartAssessmentAsync(user.Id, roleId);
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Portal");
            }
        }

        [Authorize(Roles = "Candidate")]
        [HttpPost]
        public async Task<IActionResult> SaveAnswer([FromBody] QuestionAnswerViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();
            await _assessmentService.SaveAnswerAsync(model.AssessmentId, model.QuestionId, model.SelectedAnswer);
            return Ok(new { success = true });
        }

        [Authorize(Roles = "Candidate")]
        [HttpPost]
        public async Task<IActionResult> SubmitAssessment(int assessmentId)
        {
            try
            {
                var result = await _assessmentService.SubmitAssessmentAsync(assessmentId);
                TempData["Success"] = "Assessment submitted successfully!";
                return RedirectToAction("Result", new { assessmentId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Portal");
            }
        }

        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public async Task<IActionResult> Result(int assessmentId)
        {
            try
            {
                var result = await _assessmentService.GetAssessmentResultAsync(assessmentId);
                return View(result);
            }
            catch
            {
                return RedirectToAction("Portal");
            }
        }

        [Authorize(Roles = "Candidate")]
        [HttpPost]
        public async Task<IActionResult> ReportViolation([FromBody] WarningViewModel model)
        {
            var result = await _assessmentService.HandleWarningAsync(model.AssessmentId, model.ViolationType);
            return Ok(result);
        }

        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public async Task<IActionResult> GetTimeRemaining(int assessmentId)
        {
            var remaining = await _assessmentService.GetAssessmentTimeRemainingAsync(assessmentId);
            return Ok(new { minutes = remaining });
        }

        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public IActionResult Feedback()
        {
            return View(new FeedbackViewModel());
        }

        [Authorize(Roles = "Candidate")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Feedback(FeedbackViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            await _candidateService.SubmitFeedbackAsync(user.Id, model);

            TempData["Success"] = "Thank you for your feedback!";
            return RedirectToAction("ThankYou");
        }

        [HttpGet]
        public IActionResult ThankYou()
        {
            return View();
        }

        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");
            return View(user);
        }
    }
}
