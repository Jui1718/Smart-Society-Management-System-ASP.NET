using SmartSocietyManagementSystem.Helpers;
using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession]
    public class ProfileController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(IUserRepository userRepository, IWebHostEnvironment webHostEnvironment)
        {
            _userRepository = userRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            var model = new ProfileViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                ExistingProfilePicturePath = user.ProfilePicturePath
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userRepository.GetUserByIdAsync(model.UserId);
            if (user == null)
            {
                return NotFound();
            }

            user.FullName = model.FullName;
            user.Email = model.Email;

            if (model.ProfilePicture != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ProfilePicture.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfilePicture.CopyToAsync(fileStream);
                }

                user.ProfilePicturePath = "/uploads/profiles/" + uniqueFileName;
            }

            await _userRepository.UpdateUserAsync(user);

            // Update session with the new name in case it changed
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("ProfilePicturePath", user.ProfilePicturePath ?? "");

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
public IActionResult ChangePassword()
{
    return View(new ChangePasswordViewModel());
}

[HttpPost]
public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    int userId = HttpContext.Session.GetInt32("UserId")!.Value;
    var user = await _userRepository.GetUserByIdAsync(userId);

    if (user == null)
    {
        return NotFound();
    }

    bool isCurrentPasswordValid = PasswordHasherHelper.VerifyPassword(user.PasswordHash, model.CurrentPassword);

    if (!isCurrentPasswordValid)
    {
        ModelState.AddModelError("CurrentPassword", "Current password is incorrect");
        return View(model);
    }

    user.PasswordHash = PasswordHasherHelper.HashPassword(model.NewPassword);
    await _userRepository.UpdateUserAsync(user);

    TempData["SuccessMessage"] = "Password changed successfully!";
    return RedirectToAction("Index");
}
    }
}