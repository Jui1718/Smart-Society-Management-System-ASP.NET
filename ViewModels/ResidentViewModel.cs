using System.ComponentModel.DataAnnotations;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.ViewModels
{
    public class ResidentViewModel
    {
        public int ResidentId { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(15)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Resident Type")]
        public string ResidentType { get; set; } = "Owner";

        [Required(ErrorMessage = "Move-in date is required")]
        [Display(Name = "Move-In Date")]
        [DataType(DataType.Date)]
        public DateTime MoveInDate { get; set; } = DateTime.Today;

        [Required]
        public string Status { get; set; } = "Active";

        [Required(ErrorMessage = "Please select a flat")]
        [Display(Name = "Flat")]
        public int FlatId { get; set; }

        public List<Flat>? AvailableFlats { get; set; }

        [Display(Name = "Create Login? (optional)")]
        public bool CreateLogin { get; set; }

        [Display(Name = "Login Password")]
        [DataType(DataType.Password)]
        public string? LoginPassword { get; set; }
    }
}