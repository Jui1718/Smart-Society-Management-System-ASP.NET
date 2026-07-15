using System.ComponentModel.DataAnnotations;

namespace SmartSocietyManagementSystem.ViewModels
{
    public class FlatViewModel
    {
        public int FlatId { get; set; }

        [Required(ErrorMessage = "Flat number is required")]
        [StringLength(20)]
        [Display(Name = "Flat Number")]
        public string FlatNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Floor number is required")]
        [Display(Name = "Floor Number")]
        public int FloorNumber { get; set; }

        [Required(ErrorMessage = "Flat type is required")]
        [Display(Name = "Flat Type")]
        public string FlatType { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Vacant";

        [StringLength(100)]
        [Display(Name = "Owner Name")]
        public string? OwnerName { get; set; }
    }
}