using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.API.Models
{
    public class Bill
    {
        [Key]
        public int BillId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [Required, MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        public DateTime BillDate { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("AppointmentId")]
        public Appointment? Appointment { get; set; }
    }
}
