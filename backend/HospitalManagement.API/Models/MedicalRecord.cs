using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.API.Models
{
    public class MedicalRecord
    {
        [Key]
        public int RecordId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        public string Diagnosis { get; set; } = string.Empty;

        public string? Treatment { get; set; }

        public string? Prescription { get; set; }

        public DateTime RecordDate { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("AppointmentId")]
        public Appointment? Appointment { get; set; }
    }
}
