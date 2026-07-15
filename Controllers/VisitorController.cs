using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession]
    public class VisitorController : Controller
    {
        private readonly IVisitorRepository _visitorRepository;
        private readonly IFlatRepository _flatRepository;

        public VisitorController(IVisitorRepository visitorRepository, IFlatRepository flatRepository)
        {
            _visitorRepository = visitorRepository;
            _flatRepository = flatRepository;
        }

        // GET: /Visitor
        public async Task<IActionResult> Index()
        {
            var visitors = await _visitorRepository.GetAllVisitorsAsync();
            return View(visitors);
        }

        // GET: /Visitor/Add
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var model = new VisitorViewModel
            {
                AvailableFlats = await _flatRepository.GetAllFlatsAsync()
            };
            return View(model);
        }

        // POST: /Visitor/Add
        [HttpPost]
        public async Task<IActionResult> Add(VisitorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableFlats = await _flatRepository.GetAllFlatsAsync();
                return View(model);
            }

            var visitor = new Visitor
            {
                VisitorName = model.VisitorName,
                PhoneNumber = model.PhoneNumber,
                Purpose = model.Purpose,
                FlatId = model.FlatId,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            await _visitorRepository.AddVisitorAsync(visitor);

            TempData["SuccessMessage"] = "Visitor added successfully! Awaiting approval.";
            return RedirectToAction("Index");
        }

        // POST: /Visitor/Approve/5
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var visitor = await _visitorRepository.GetVisitorByIdAsync(id);
            if (visitor == null)
            {
                return NotFound();
            }

            visitor.Status = "Approved";
            visitor.EntryTime = DateTime.Now;

            await _visitorRepository.UpdateVisitorAsync(visitor);

            TempData["SuccessMessage"] = "Visitor approved and entry logged!";
            return RedirectToAction("Index");
        }

        // POST: /Visitor/Reject/5
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var visitor = await _visitorRepository.GetVisitorByIdAsync(id);
            if (visitor == null)
            {
                return NotFound();
            }

            visitor.Status = "Rejected";

            await _visitorRepository.UpdateVisitorAsync(visitor);

            TempData["SuccessMessage"] = "Visitor rejected.";
            return RedirectToAction("Index");
        }

        // POST: /Visitor/MarkExit/5
        [HttpPost]
        public async Task<IActionResult> MarkExit(int id)
        {
            var visitor = await _visitorRepository.GetVisitorByIdAsync(id);
            if (visitor == null)
            {
                return NotFound();
            }

            visitor.ExitTime = DateTime.Now;

            await _visitorRepository.UpdateVisitorAsync(visitor);

            TempData["SuccessMessage"] = "Visitor exit logged!";
            return RedirectToAction("Index");
        }

        // GET: /Visitor/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var visitor = await _visitorRepository.GetVisitorByIdAsync(id);
            if (visitor == null)
            {
                return NotFound();
            }
            return View(visitor);
        }

        // POST: /Visitor/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _visitorRepository.DeleteVisitorAsync(id);
            TempData["SuccessMessage"] = "Visitor record deleted.";
            return RedirectToAction("Index");
        }
    }
}