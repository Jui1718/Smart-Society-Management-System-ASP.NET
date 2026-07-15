using System.ComponentModel.DataAnnotations;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.ViewModels
{
    public class MaintenanceViewModel
    {
        public int PaymentId { get; set; }

        [Required(ErrorMessage = "Please select a resident")]
        [Display(Name = "Resident")]
        public int ResidentId { get; set; }

        [Required(ErrorMessage = "Billing month is required")]
        [Display(Name = "Billing Month")]
        public string BillingMonth { get; set; } = string.Empty;

        [Required(ErrorMessage = "Amount is required")]
        [Range(1, 1000000, ErrorMessage = "Enter a valid amount")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Due date is required")]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(15);

        public List<Resident>? AvailableResidents { get; set; }
    }
}