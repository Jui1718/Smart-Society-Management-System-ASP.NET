using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession]
    public class NoticeController : Controller
    {
        private readonly INoticeRepository _noticeRepository;

        public NoticeController(INoticeRepository noticeRepository)
        {
            _noticeRepository = noticeRepository;
        }

        public async Task<IActionResult> Index()
        {
            var notices = await _noticeRepository.GetAllNoticesAsync();
            return View(notices);
        }

        [HttpGet]
        public IActionResult Add()
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }

            return View(new NoticeViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Add(NoticeViewModel model)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var notice = new Notice
            {
                Title = model.Title,
                Content = model.Content,
                Priority = model.Priority,
                PostedDate = DateTime.Now,
                ExpiryDate = model.ExpiryDate
            };

            await _noticeRepository.AddNoticeAsync(notice);
            TempData["SuccessMessage"] = "Notice posted successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }

            var notice = await _noticeRepository.GetNoticeByIdAsync(id);
            if (notice == null)
            {
                return NotFound();
            }

            var model = new NoticeViewModel
            {
                NoticeId = notice.NoticeId,
                Title = notice.Title,
                Content = notice.Content,
                Priority = notice.Priority,
                ExpiryDate = notice.ExpiryDate
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(NoticeViewModel model)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var notice = await _noticeRepository.GetNoticeByIdAsync(model.NoticeId);
            if (notice == null)
            {
                return NotFound();
            }

            notice.Title = model.Title;
            notice.Content = model.Content;
            notice.Priority = model.Priority;
            notice.ExpiryDate = model.ExpiryDate;

            await _noticeRepository.UpdateNoticeAsync(notice);
            TempData["SuccessMessage"] = "Notice updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }

            var notice = await _noticeRepository.GetNoticeByIdAsync(id);
            if (notice == null)
            {
                return NotFound();
            }
            return View(notice);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }

            await _noticeRepository.DeleteNoticeAsync(id);
            TempData["SuccessMessage"] = "Notice deleted.";
            return RedirectToAction("Index");
        }
    }
}