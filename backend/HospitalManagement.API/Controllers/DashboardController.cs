using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Services;

namespace HospitalManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// Get dashboard summary data
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<DashboardDto>> GetDashboard()
        {
            var dashboard = await _dashboardService.GetDashboardAsync();
            return Ok(dashboard);
        }

        /// <summary>
        /// Get dashboard chart data
        /// </summary>
        [HttpGet("charts")]
        public async Task<ActionResult<DashboardChartDataDto>> GetChartData()
        {
            var charts = await _dashboardService.GetChartDataAsync();
            return Ok(charts);
        }
    }
}
