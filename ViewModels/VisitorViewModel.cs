using System.ComponentModel.DataAnnotations;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.ViewModels
{
    public class VisitorViewModel
    {
        public int VisitorId { get; set; }

        [Required(ErrorMessage = "Visitor name is required")]
        [StringLength(100)]
        [Display(Name = "Visitor Name")]
        public string VisitorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [StringLength(15)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Purpose is required")]
        public string Purpose { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a flat")]
        [Display(Name = "Visiting Flat")]
        public int FlatId { get; set; }

        public List<Flat>? AvailableFlats { get; set; }
    }
}