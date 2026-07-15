using System.ComponentModel.DataAnnotations;

namespace SmartSocietyManagementSystem.Models
{
    public class Notice
    {
        [Key]
        public int NoticeId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Priority { get; set; } = "Normal"; // Normal or Urgent

        [Required]
        public DateTime PostedDate { get; set; } = DateTime.Now;

        public DateTime? ExpiryDate { get; set; }
    }
}