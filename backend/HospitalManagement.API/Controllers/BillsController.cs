using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Services;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BillsController : ControllerBase
    {
        private readonly IBillService _billService;

        public BillsController(IBillService billService)
        {
            _billService = billService;
        }

        /// <summary>
        /// Get all bills
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<BillDto>>> GetAll()
        {
            var bills = await _billService.GetAllAsync();
            return Ok(bills);
        }

        /// <summary>
        /// Get bills by patient
        /// </summary>
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<IEnumerable<BillDto>>> GetByPatient(int patientId)
        {
            if (User.IsInRole("User"))
            {
                var claimId = User.FindFirst("PatientId")?.Value;
                if (claimId == null || patientId.ToString() != claimId)
                    return Forbid();
            }
            var bills = await _billService.GetByPatientAsync(patientId);
            return Ok(bills);
        }

        /// <summary>
        /// Generate a new bill
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BillDto>> Create([FromBody] CreateBillDto dto)
        {
            var bill = await _billService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), bill);
        }

        /// <summary>
        /// Update bill payment status
        /// </summary>
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BillDto>> UpdateStatus(int id, [FromBody] UpdateBillStatusDto dto)
        {
            var bill = await _billService.UpdateStatusAsync(id, dto);
            if (bill == null) return NotFound();
            return Ok(bill);
        }
    }
}
