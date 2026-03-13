using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Services;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        /// <summary>
        /// Get all patients
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll()
        {
            var patients = await _patientService.GetAllAsync();
            return Ok(patients);
        }

        /// <summary>
        /// Get patient by id
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PatientDto>> GetById(int id)
        {
            var patient = await _patientService.GetByIdAsync(id);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        /// <summary>
        /// Create a new patient
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientDto dto)
        {
            var patient = await _patientService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = patient.PatientId }, patient);
        }

        /// <summary>
        /// Update patient
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PatientDto>> Update(int id, [FromBody] UpdatePatientDto dto)
        {
            var patient = await _patientService.UpdateAsync(id, dto);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        /// <summary>
        /// Delete patient
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _patientService.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// Get logged-in user's profile
        /// </summary>
        [HttpGet("profile")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult<PatientDto>> GetProfile()
        {
            var patientIdClaim = User.FindFirst("PatientId")?.Value;
            if (string.IsNullOrEmpty(patientIdClaim) || !int.TryParse(patientIdClaim, out int patientId))
                return Unauthorized(new { message = "Patient profile not found." });

            var patient = await _patientService.GetByIdAsync(patientId);
            if (patient == null) return NotFound();
            return Ok(patient);
        }

        /// <summary>
        /// Update logged-in user's profile
        /// </summary>
        [HttpPut("profile")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult<PatientDto>> UpdateProfile([FromBody] UpdatePatientDto dto)
        {
            var patientIdClaim = User.FindFirst("PatientId")?.Value;
            if (string.IsNullOrEmpty(patientIdClaim) || !int.TryParse(patientIdClaim, out int patientId))
                return Unauthorized(new { message = "Patient profile not found." });

            var patient = await _patientService.UpdateAsync(patientId, dto);
            if (patient == null) return NotFound();
            return Ok(patient);
        }
    }
}
