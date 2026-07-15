using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.ViewModels;
using SmartSocietyManagementSystem.Helpers;

namespace SmartSocietyManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository;

        public AccountController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userRepository.GetUserByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }

            bool isPasswordValid = PasswordHasherHelper.VerifyPassword(user.PasswordHash, model.Password);

            if (!isPasswordValid)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetInt32("RoleId", user.RoleId);
            HttpContext.Session.SetString("RoleName", user.Role?.RoleName ?? "");
            HttpContext.Session.SetString("ProfilePicturePath", user.ProfilePicturePath ?? "");

            if (user.RoleId == 2) // Resident
            {
                return RedirectToAction("Index", "ResidentDashboard");
            }
            else if (user.RoleId == 3) // Security
            {
                return RedirectToAction("Index", "SecurityDashboard");
            }

            return RedirectToAction("Index", "Home"); // Admin
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userRepository.GetUserByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "No account found with that email address");
                return View(model);
            }

            string token = Guid.NewGuid().ToString();
            user.PasswordResetToken = token;
            user.ResetTokenExpiry = DateTime.Now.AddMinutes(30);

            await _userRepository.UpdateUserAsync(user);

            string resetLink = Url.Action("ResetPassword", "Account", new { token = token }, Request.Scheme)!;

            ViewBag.DemoResetLink = resetLink;
            return View("ForgotPasswordConfirmation");
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token)
        {
            var user = await _userRepository.GetUserByResetTokenAsync(token);

            if (user == null || user.ResetTokenExpiry < DateTime.Now)
            {
                return View("ResetLinkExpired");
            }

            var model = new ResetPasswordViewModel { Token = token };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userRepository.GetUserByResetTokenAsync(model.Token);

            if (user == null || user.ResetTokenExpiry < DateTime.Now)
            {
                return View("ResetLinkExpired");
            }

            user.PasswordHash = PasswordHasherHelper.HashPassword(model.NewPassword);
            user.PasswordResetToken = null;
            user.ResetTokenExpiry = null;

            await _userRepository.UpdateUserAsync(user);

            TempData["SuccessMessage"] = "Password reset successfully! Please login with your new password.";
            return RedirectToAction("Login");
        }
    }
}