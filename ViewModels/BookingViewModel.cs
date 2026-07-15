using System.ComponentModel.DataAnnotations;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.ViewModels
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Please select a facility")]
        [Display(Name = "Facility Type")]
        public string FacilityType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Booking date is required")]
        [Display(Name = "Booking Date")]
        [DataType(DataType.Date)]
        public DateTime BookingDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Time slot is required")]
        [Display(Name = "Time Slot")]
        public string TimeSlot { get; set; } = string.Empty;

        [Required(ErrorMessage = "Purpose is required")]
        public string Purpose { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a resident")]
        [Display(Name = "Booked By")]
        public int ResidentId { get; set; }

        public List<Resident>? AvailableResidents { get; set; }
    }
}