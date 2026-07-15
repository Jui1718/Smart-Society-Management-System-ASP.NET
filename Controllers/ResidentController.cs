using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Helpers;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession("Admin")]    
    public class ResidentController : Controller
    {
        private readonly IResidentRepository _residentRepository;
        private readonly IFlatRepository _flatRepository;
        private readonly IUserRepository _userRepository;

        public ResidentController(IResidentRepository residentRepository, IFlatRepository flatRepository, IUserRepository userRepository)
        {
            _residentRepository = residentRepository;
            _flatRepository = flatRepository;
            _userRepository = userRepository;
        }

        // GET: /Resident
        public async Task<IActionResult> Index()
        {
            var residents = await _residentRepository.GetAllResidentsAsync();
            return View(residents);
        }

        // GET: /Resident/Add
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var model = new ResidentViewModel
            {
                AvailableFlats = await _flatRepository.GetAllFlatsAsync()
            };
            return View(model);
        }

        // POST: /Resident/Add
        [HttpPost]
        public async Task<IActionResult> Add(ResidentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableFlats = await _flatRepository.GetAllFlatsAsync();
                return View(model);
            }

            if (model.CreateLogin && string.IsNullOrWhiteSpace(model.LoginPassword))
            {
                ModelState.AddModelError("LoginPassword", "Password is required to create a login");
                model.AvailableFlats = await _flatRepository.GetAllFlatsAsync();
                return View(model);
            }

            int? linkedUserId = null;

            if (model.CreateLogin)
            {
                var existingUser = await _userRepository.GetUserByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "A login already exists with this email");
                    model.AvailableFlats = await _flatRepository.GetAllFlatsAsync();
                    return View(model);
                }

                var newUser = new User
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    PasswordHash = PasswordHasherHelper.HashPassword(model.LoginPassword!),
                    RoleId = 2 // Resident role
                };

                await _userRepository.AddUserAsync(newUser);
                linkedUserId = newUser.UserId;
            }

            var resident = new Resident
            {
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                ResidentType = model.ResidentType,
                MoveInDate = model.MoveInDate,
                Status = model.Status,
                FlatId = model.FlatId,
                UserId = linkedUserId
            };

            await _residentRepository.AddResidentAsync(resident);

            TempData["SuccessMessage"] = "Resident added successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Resident/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var resident = await _residentRepository.GetResidentByIdAsync(id);
            if (resident == null)
            {
                return NotFound();
            }

            var model = new ResidentViewModel
            {
                ResidentId = resident.ResidentId,
                FullName = resident.FullName,
                Email = resident.Email,
                PhoneNumber = resident.PhoneNumber,
                ResidentType = resident.ResidentType,
                MoveInDate = resident.MoveInDate,
                Status = resident.Status,
                FlatId = resident.FlatId,
                AvailableFlats = await _flatRepository.GetAllFlatsAsync()
            };

            return View(model);
        }

        // POST: /Resident/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(ResidentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableFlats = await _flatRepository.GetAllFlatsAsync();
                return View(model);
            }

            var resident = new Resident
            {
                ResidentId = model.ResidentId,
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                ResidentType = model.ResidentType,
                MoveInDate = model.MoveInDate,
                Status = model.Status,
                FlatId = model.FlatId
            };

            await _residentRepository.UpdateResidentAsync(resident);

            TempData["SuccessMessage"] = "Resident updated successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Resident/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var resident = await _residentRepository.GetResidentByIdAsync(id);
            if (resident == null)
            {
                return NotFound();
            }
            return View(resident);
        }

        // POST: /Resident/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _residentRepository.DeleteResidentAsync(id);
            TempData["SuccessMessage"] = "Resident deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}