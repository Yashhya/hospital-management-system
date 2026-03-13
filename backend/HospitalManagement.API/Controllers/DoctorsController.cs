using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Services;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        /// <summary>
        /// Get all doctors
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll()
        {
            var doctors = await _doctorService.GetAllAsync();
            return Ok(doctors);
        }

        /// <summary>
        /// Get doctor by id
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<DoctorDto>> GetById(int id)
        {
            var doctor = await _doctorService.GetByIdAsync(id);
            if (doctor == null) return NotFound();
            return Ok(doctor);
        }

        /// <summary>
        /// Get doctors by specialization
        /// </summary>
        [HttpGet("specialization/{specializationId}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetBySpecialization(int specializationId)
        {
            var doctors = await _doctorService.GetBySpecializationAsync(specializationId);
            return Ok(doctors);
        }

        /// <summary>
        /// Get all specializations
        /// </summary>
        [HttpGet("specializations")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<IEnumerable<SpecializationDto>>> GetSpecializations()
        {
            var specializations = await _doctorService.GetSpecializationsAsync();
            return Ok(specializations);
        }

        /// <summary>
        /// Add new doctor
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DoctorDto>> Create([FromBody] CreateDoctorDto dto)
        {
            var doctor = await _doctorService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = doctor.DoctorId }, doctor);
        }

        /// <summary>
        /// Update doctor
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DoctorDto>> Update(int id, [FromBody] UpdateDoctorDto dto)
        {
            var doctor = await _doctorService.UpdateAsync(id, dto);
            if (doctor == null) return NotFound();
            return Ok(doctor);
        }

        /// <summary>
        /// Delete doctor
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _doctorService.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
