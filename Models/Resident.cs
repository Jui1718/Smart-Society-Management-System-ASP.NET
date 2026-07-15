using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartSocietyManagementSystem.Models
{
    public class Resident
    {
        [Key]
        public int ResidentId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string ResidentType { get; set; } = "Owner"; // Owner or Tenant

        [Required]
        public DateTime MoveInDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active or Inactive

        // Foreign Key column
        [Required]
        public int FlatId { get; set; }

        // Navigation Property
        [ForeignKey("FlatId")]
        public Flat? Flat { get; set; }

        public int? UserId { get; set; }

[ForeignKey("UserId")]
public User? User { get; set; }
    }
}