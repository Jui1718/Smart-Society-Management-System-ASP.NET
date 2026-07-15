using System.ComponentModel.DataAnnotations;

namespace SmartSocietyManagementSystem.ViewModels
{
    public class NoticeViewModel
    {
        public int NoticeId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Content is required")]
        public string Content { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = "Normal";

        [Display(Name = "Expiry Date (optional)")]
        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }
    }
}