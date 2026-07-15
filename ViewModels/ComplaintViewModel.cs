using System.ComponentModel.DataAnnotations;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.ViewModels
{
    public class ComplaintViewModel
    {
        public int ComplaintId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a resident")]
        [Display(Name = "Raised By")]
        public int ResidentId { get; set; }

        public List<Resident>? AvailableResidents { get; set; }

        [StringLength(150)]
        [Display(Name = "Assigned To (optional)")]
        public string? AssignedTo { get; set; }
    }
}