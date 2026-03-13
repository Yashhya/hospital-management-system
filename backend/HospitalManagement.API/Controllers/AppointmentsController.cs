using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Services;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        /// <summary>
        /// Get all appointments
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll()
        {
            var appointments = await _appointmentService.GetAllAsync();
            return Ok(appointments);
        }

        /// <summary>
        /// Get appointment by id
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<AppointmentDto>> GetById(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);
            if (appointment == null) return NotFound();

            if (User.IsInRole("User"))
            {
                var patientIdClaim = User.FindFirst("PatientId")?.Value;
                if (patientIdClaim == null || appointment.PatientId.ToString() != patientIdClaim)
                    return Forbid();
            }

            return Ok(appointment);
        }

        /// <summary>
        /// Get appointments by doctor
        /// </summary>
        [HttpGet("doctor/{doctorId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByDoctor(int doctorId)
        {
            var appointments = await _appointmentService.GetByDoctorAsync(doctorId);
            return Ok(appointments);
        }

        /// <summary>
        /// Get appointments by patient
        /// </summary>
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetByPatient(int patientId)
        {
            if (User.IsInRole("User"))
            {
                var claimId = User.FindFirst("PatientId")?.Value;
                if (claimId == null || patientId.ToString() != claimId)
                    return Forbid();
            }

            var appointments = await _appointmentService.GetByPatientAsync(patientId);
            return Ok(appointments);
        }

        /// <summary>
        /// Book new appointment
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentDto dto)
        {
            if (User.IsInRole("User"))
            {
                var claimId = User.FindFirst("PatientId")?.Value;
                if (claimId == null) return Forbid();
                dto.PatientId = int.Parse(claimId); // Force user's own PatientId
            }

            var appointment = await _appointmentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = appointment.AppointmentId }, appointment);
        }

        /// <summary>
        /// Cancel appointment
        /// </summary>
        [HttpPut("{id}/cancel")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Cancel(int id)
        {
            if (User.IsInRole("User"))
            {
                var appt = await _appointmentService.GetByIdAsync(id);
                if (appt == null) return NotFound();
                var claimId = User.FindFirst("PatientId")?.Value;
                if (claimId == null || appt.PatientId.ToString() != claimId)
                    return Forbid();
            }

            var result = await _appointmentService.CancelAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Appointment cancelled successfully" });
        }

        /// <summary>
        /// Update appointment status
        /// </summary>
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateAppointmentStatusDto statusDto)
        {
            var result = await _appointmentService.UpdateStatusAsync(id, statusDto.Status);
            if (!result) return NotFound();
            return Ok(new { message = "Status updated successfully" });
        }
    }
}
