using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession]
    public class BookingController : Controller
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IResidentRepository _residentRepository;

        public BookingController(IBookingRepository bookingRepository, IResidentRepository residentRepository)
        {
            _bookingRepository = bookingRepository;
            _residentRepository = residentRepository;
        }

        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingRepository.GetAllBookingsAsync();

            var roleName = HttpContext.Session.GetString("RoleName");
            if (roleName == "Resident")
            {
                int userId = HttpContext.Session.GetInt32("UserId")!.Value;
                bookings = bookings.Where(b => b.Resident != null && b.Resident.UserId == userId).ToList();
            }

            return View(bookings);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var model = new BookingViewModel
            {
                AvailableResidents = await _residentRepository.GetAllResidentsAsync()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Add(BookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableResidents = await _residentRepository.GetAllResidentsAsync();
                return View(model);
            }

            var booking = new Booking
            {
                FacilityType = model.FacilityType,
                BookingDate = model.BookingDate,
                TimeSlot = model.TimeSlot,
                Purpose = model.Purpose,
                ResidentId = model.ResidentId,
                Status = "Pending",
                RequestedDate = DateTime.Now
            };

            await _bookingRepository.AddBookingAsync(booking);
            TempData["SuccessMessage"] = "Booking request submitted successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }       

            var booking = await _bookingRepository.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            booking.Status = "Approved";
            await _bookingRepository.UpdateBookingAsync(booking);

            TempData["SuccessMessage"] = "Booking approved!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }

            var booking = await _bookingRepository.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            booking.Status = "Rejected";
            await _bookingRepository.UpdateBookingAsync(booking);

            TempData["SuccessMessage"] = "Booking rejected.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }

                await _bookingRepository.DeleteBookingAsync(id);
                TempData["SuccessMessage"] = "Booking deleted.";
                return RedirectToAction("Index");
        }
    }
}