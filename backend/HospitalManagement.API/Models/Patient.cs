using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.Models
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        public int? UserId { get; set; }

        [Required, MaxLength(200)]
        public string PatientName { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Email { get; set; }

        public string? Address { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public User? User { get; set; }
    }
}
