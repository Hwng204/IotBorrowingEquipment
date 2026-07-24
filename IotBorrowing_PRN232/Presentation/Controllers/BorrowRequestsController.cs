using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using System.Security.Claims;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [Authorize]
    public class BorrowRequestsController : ODataController
    {
        private readonly IBorrowRequestService _borrowRequestService;

        public BorrowRequestsController(IBorrowRequestService borrowRequestService)
        {
            _borrowRequestService = borrowRequestService;
        }

        [HttpPost("api/BorrowRequests")]
        [Authorize(Roles = "User,Teacher")]
        public async Task<IActionResult> Create([FromBody] CreateBorrowRequestDto request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            var result = await _borrowRequestService.CreateBorrowRequestAsync(userId, userRole ?? "", request);
            return Ok(result);
        }

        [HttpGet("api/BorrowRequests/all")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetAll([FromQuery] string? status)
        {
            var result = await _borrowRequestService.GetAllBorrowRequestsAsync(status);
            return Ok(result);
        }

        [HttpGet("odata/BorrowRequests")]
        [EnableQuery]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Get()
        {
            var result = await _borrowRequestService.GetAllBorrowRequestsAsync(null);
            return Ok(result);
        }

        [HttpGet("api/BorrowRequests/my")]
        public async Task<IActionResult> GetMyRequests()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            var result = await _borrowRequestService.GetMyBorrowRequestsAsync(userId);
            return Ok(result);
        }

        [HttpPost("api/BorrowRequests/{id}/cancel")]
        [Authorize(Roles = "User,Teacher")]
        public async Task<IActionResult> Cancel(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            await _borrowRequestService.CancelBorrowRequestAsync(id, userId);
            return Ok(new { message = "Request cancelled successfully" });
        }
    }
}
