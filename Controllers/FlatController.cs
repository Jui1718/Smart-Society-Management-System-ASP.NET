using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession("Admin")]    
    public class FlatController : Controller
    {
        private readonly IFlatRepository _flatRepository;

        public FlatController(IFlatRepository flatRepository)
        {
            _flatRepository = flatRepository;
        }

        // GET: /Flat
        public async Task<IActionResult> Index()
        {
            var flats = await _flatRepository.GetAllFlatsAsync();
            return View(flats);
        }

        // GET: /Flat/Add
        [HttpGet]
        public IActionResult Add()
        {
            return View(new FlatViewModel());
        }

        // POST: /Flat/Add
        [HttpPost]
        public async Task<IActionResult> Add(FlatViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var flat = new Flat
            {
                FlatNumber = model.FlatNumber,
                FloorNumber = model.FloorNumber,
                FlatType = model.FlatType,
                Status = model.Status,
                OwnerName = model.OwnerName
            };

            await _flatRepository.AddFlatAsync(flat);

            TempData["SuccessMessage"] = "Flat added successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Flat/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var flat = await _flatRepository.GetFlatByIdAsync(id);
            if (flat == null)
            {
                return NotFound();
            }

            var model = new FlatViewModel
            {
                FlatId = flat.FlatId,
                FlatNumber = flat.FlatNumber,
                FloorNumber = flat.FloorNumber,
                FlatType = flat.FlatType,
                Status = flat.Status,
                OwnerName = flat.OwnerName
            };

            return View(model);
        }

        // POST: /Flat/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(FlatViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var flat = new Flat
            {
                FlatId = model.FlatId,
                FlatNumber = model.FlatNumber,
                FloorNumber = model.FloorNumber,
                FlatType = model.FlatType,
                Status = model.Status,
                OwnerName = model.OwnerName
            };

            await _flatRepository.UpdateFlatAsync(flat);

            TempData["SuccessMessage"] = "Flat updated successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Flat/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var flat = await _flatRepository.GetFlatByIdAsync(id);
            if (flat == null)
            {
                return NotFound();
            }

            return View(flat);
        }

        // POST: /Flat/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _flatRepository.DeleteFlatAsync(id);
            TempData["SuccessMessage"] = "Flat deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}