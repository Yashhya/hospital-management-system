using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.API.DTOs
{
    // ==================== Auth DTOs ====================
    public class LoginDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }

    public class RegisterDto
    {
        [Required, MinLength(3), MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, MinLength(6), MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        [Required, Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? FullName { get; set; }
    }

    public class RegisterResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Username { get; set; }
    }

    // ==================== Patient DTOs ====================
    public class PatientDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime RegistrationDate { get; set; }
    }

    public class CreatePatientDto
    {
        [Required, MaxLength(200)]
        public string PatientName { get; set; } = string.Empty;
        [Required]
        public string Gender { get; set; } = string.Empty;
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    public class UpdatePatientDto
    {
        [Required, MaxLength(200)]
        public string PatientName { get; set; } = string.Empty;
        [Required]
        public string Gender { get; set; } = string.Empty;
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    // ==================== Doctor DTOs ====================
    public class DoctorDto
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public int SpecializationId { get; set; }
        public string SpecializationName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int ExperienceYears { get; set; }
    }

    public class CreateDoctorDto
    {
        [Required, MaxLength(200)]
        public string DoctorName { get; set; } = string.Empty;
        [Required]
        public int SpecializationId { get; set; }
        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? Email { get; set; }
        public int ExperienceYears { get; set; }
    }

    public class UpdateDoctorDto
    {
        [Required, MaxLength(200)]
        public string DoctorName { get; set; } = string.Empty;
        [Required]
        public int SpecializationId { get; set; }
        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? Email { get; set; }
        public int ExperienceYears { get; set; }
    }

    // ==================== Specialization DTOs ====================
    public class SpecializationDto
    {
        public int SpecializationId { get; set; }
        public string SpecializationName { get; set; } = string.Empty;
    }

    // ==================== Appointment DTOs ====================
    public class AppointmentDto
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAppointmentDto
    {
        [Required]
        public int PatientId { get; set; }
        [Required]
        public int DoctorId { get; set; }
        [Required]
        public DateTime AppointmentDate { get; set; }
        [Required]
        public string AppointmentTime { get; set; } = string.Empty;
    }

    public class UpdateAppointmentStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }

    // ==================== Medical Record DTOs ====================
    public class MedicalRecordDto
    {
        public int RecordId { get; set; }
        public int AppointmentId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string? Treatment { get; set; }
        public string? Prescription { get; set; }
        public DateTime RecordDate { get; set; }
    }

    public class CreateMedicalRecordDto
    {
        [Required]
        public int AppointmentId { get; set; }
        [Required]
        public string Diagnosis { get; set; } = string.Empty;
        public string? Treatment { get; set; }
        public string? Prescription { get; set; }
    }

    public class UpdateMedicalRecordDto
    {
        [Required]
        public string Diagnosis { get; set; } = string.Empty;
        public string? Treatment { get; set; }
        public string? Prescription { get; set; }
    }

    // ==================== Bill DTOs ====================
    public class BillDto
    {
        public int BillId { get; set; }
        public int AppointmentId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime BillDate { get; set; }
    }

    public class CreateBillDto
    {
        [Required]
        public int AppointmentId { get; set; }
        [Required]
        public decimal TotalAmount { get; set; }
    }

    public class UpdateBillStatusDto
    {
        [Required]
        public string PaymentStatus { get; set; } = string.Empty;
    }

    // ==================== Dashboard DTOs ====================
    public class DashboardDto
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalAppointments { get; set; }
        public int TodaysAppointments { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingBills { get; set; }
    }

    public class ChartDataPointDto
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public class DashboardChartDataDto
    {
        public List<ChartDataPointDto> MonthlyProfit { get; set; } = new();
        public List<ChartDataPointDto> AppointmentsPerDay { get; set; } = new();
        public List<ChartDataPointDto> PatientRegistrationGrowth { get; set; } = new();
    }
}
