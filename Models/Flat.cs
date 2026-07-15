using System.ComponentModel.DataAnnotations;

namespace SmartSocietyManagementSystem.Models
{
    public class Flat
    {
        [Key]
        public int FlatId { get; set; }

        [Required]
        [StringLength(20)]
        public string FlatNumber { get; set; } = string.Empty;

        [Required]
        public int FloorNumber { get; set; }

        [Required]
        [StringLength(20)]
        public string FlatType { get; set; } = string.Empty; // e.g., 1BHK, 2BHK, 3BHK

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Vacant"; // Vacant or Occupied

        [StringLength(100)]
        public string? OwnerName { get; set; }

        // Navigation Property: one Flat can have many Residents (over time, e.g. tenants moving in/out)
        public ICollection<Resident>? Residents { get; set; }
    }
}