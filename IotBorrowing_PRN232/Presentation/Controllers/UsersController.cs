using System.Security.Claims;
using IotBorrowingManagement.DTOs.User;
using IotBorrowingManagement.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        public class UserQueryParameters
        {
            public int PageNumber { get; set; } = 1;
            public int PageSize { get; set; } = 10;
            public string? Search { get; set; }
            public string? Role { get; set; }
        }

        public class ProfileUpdateDto
        {
            public string FullName { get; set; } = null!;
            public string Email { get; set; } = null!;
        }

        public class ChangePasswordDto
        {
            public string CurrentPassword { get; set; } = null!;
            public string NewPassword { get; set; } = null!;
        }

        // GET: api/users (Admin & Staff)
        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetUsers([FromQuery] UserQueryParameters query)
        {
            if (query.PageNumber < 1) query.PageNumber = 1;
            if (query.PageSize < 1) query.PageSize = 10;

            var pagedUsers = await _userService.GetPagedUsersAsync(query.PageNumber, query.PageSize, query.Search, query.Role);
            return Ok(pagedUsers);
        }

        // GET: api/users/profile (Any Authenticated User)
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Unauthorized(new { message = "Không tìm thấy thông tin đăng nhập!" });
            }

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản người dùng!" });
            }

            return Ok(user);
        }

        // PUT: api/users/profile (Any Authenticated User)
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] ProfileUpdateDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Unauthorized(new { message = "Không tìm thấy thông tin đăng nhập!" });
            }

            var isSuccess = await _userService.UpdateProfileAsync(userId, dto.FullName, dto.Email);
            if (!isSuccess)
            {
                return NotFound(new { message = "Cập nhật hồ sơ thất bại!" });
            }

            return Ok(new { message = "Đã cập nhật thông tin cá nhân thành công!" });
        }

        // POST: api/users/change-password (Any Authenticated User)
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return Unauthorized(new { message = "Không tìm thấy thông tin đăng nhập!" });
            }

            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) || string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return BadRequest(new { message = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới!" });
            }

            var (success, message) = await _userService.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword);
            if (!success)
            {
                return BadRequest(new { message });
            }

            return Ok(new { message });
        }

        // GET: api/users/5 (Admin & Staff)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetUserById([FromRoute] int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản người dùng này!" });
            }
            return Ok(user);
        }

        // PUT: api/users/5 (Admin only)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isSuccess = await _userService.UpdateUserAsync(id, dto);
            if (!isSuccess)
            {
                return NotFound(new { message = "Cập nhật thất bại. Không tìm thấy tài khoản người dùng yêu cầu!" });
            }

            return Ok(new { message = "Đã cập nhật thông tin tài khoản thành công!" });
        }
    }
}