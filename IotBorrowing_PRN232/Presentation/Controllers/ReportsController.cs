using IotBorrowing_PRN232.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Staff")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
            
        }

        [HttpGet("borrow-summary")]
        public async Task<IActionResult> GetBorrowSummary()
        {
            var result = await _reportService.GetBorrowSummaryAsync();
            return Ok(result);
        }

        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdue()
        {
            var result = await _reportService.GetOverdueAndPenaltiesAsync();
            return Ok(result);
        }

        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var result = await _reportService.GetDashboardStatsAsync();
            return Ok(result);
        }

        [HttpGet("admin-dashboard")]
        public async Task<IActionResult> GetAdminDashboardStats()
        {
            var result = await _reportService.GetAdminDashboardStatsAsync();
            return Ok(result);
        }

        [HttpGet("staff-dashboard")]
        public async Task<IActionResult> GetStaffDashboardStats()
        {
            var result = await _reportService.GetStaffDashboardStatsAsync();
            return Ok(result);
        }
    }
}
