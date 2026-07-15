using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartSocietyManagementSystem.Models
{
    public class MaintenancePayment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int ResidentId { get; set; }

        [ForeignKey("ResidentId")]
        public Resident? Resident { get; set; }

        [Required]
        [StringLength(20)]
        public string BillingMonth { get; set; } = string.Empty; // e.g., "July 2026"

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending or Paid

        public DateTime? PaymentDate { get; set; }

        [Required]
        public DateTime GeneratedDate { get; set; } = DateTime.Now;
    }
}