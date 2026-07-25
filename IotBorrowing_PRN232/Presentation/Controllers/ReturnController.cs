using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Staff,Admin")]
    public class ReturnController : ControllerBase
    {
        private readonly IReturnAndPenaltyService _service;

        public ReturnController(IReturnAndPenaltyService service)
        {
            _service = service;
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var staffIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(staffIdStr, out int staffId)) return Unauthorized();

            await _service.ApproveRequestAsync(id, staffId);
            return Ok(new { message = "Approved successfully" });
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var staffIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(staffIdStr, out int staffId)) return Unauthorized();

            await _service.RejectRequestAsync(id, staffId);
            return Ok(new { message = "Rejected successfully" });
        }

        [HttpPost("{id}/return")]
        public async Task<IActionResult> Return(int id, [FromBody] ReturnEquipmentDto request)
        {
            var staffIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(staffIdStr, out int staffId)) return Unauthorized();

            await _service.ReturnEquipmentAsync(id, staffId, request);
            return Ok(new { message = "Returned successfully" });
        }

        [HttpPost("penalty")]
        public async Task<IActionResult> CreatePenalty([FromBody] CreatePenaltyDto request)
        {
            await _service.CreatePenaltyAsync(request);
            return Ok(new { message = "Đã áp dụng án phạt vi phạm thành công!" });
        }
    }
}
