using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Services;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecordService;

        public MedicalRecordsController(IMedicalRecordService medicalRecordService)
        {
            _medicalRecordService = medicalRecordService;
        }

        /// <summary>
        /// Get all medical records
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<MedicalRecordDto>>> GetAll()
        {
            var records = await _medicalRecordService.GetAllAsync();
            return Ok(records);
        }

        /// <summary>
        /// Get medical records by patient
        /// </summary>
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<IEnumerable<MedicalRecordDto>>> GetByPatient(int patientId)
        {
            if (User.IsInRole("User"))
            {
                var claimId = User.FindFirst("PatientId")?.Value;
                if (claimId == null || patientId.ToString() != claimId)
                    return Forbid();
            }
            var records = await _medicalRecordService.GetByPatientAsync(patientId);
            return Ok(records);
        }

        /// <summary>
        /// Add medical record
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<MedicalRecordDto>> Create([FromBody] CreateMedicalRecordDto dto)
        {
            var record = await _medicalRecordService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), record);
            return CreatedAtAction(nameof(GetAll), record);
        }

        /// <summary>
        /// Update medical record
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<MedicalRecordDto>> Update(int id, [FromBody] UpdateMedicalRecordDto dto)
        {
            var record = await _medicalRecordService.UpdateAsync(id, dto);
            if (record == null) return NotFound();
            return Ok(record);
        }
    }
}
