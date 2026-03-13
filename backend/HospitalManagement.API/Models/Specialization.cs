using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.Models
{
    public class Specialization
    {
        [Key]
        public int SpecializationId { get; set; }

        [Required, MaxLength(200)]
        public string SpecializationName { get; set; } = string.Empty;

        // Navigation
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
