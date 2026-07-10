using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Core.Application.Interfaces;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await _authService.LoginAsync(loginDto);

            if (result == null)
                return Unauthorized(new { message = "Invalid email or password!" }); 

            return Ok(result); 
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var isSuccess = await _authService.RegisterAsync(registerDto);

            if (!isSuccess)
                return BadRequest(new { message = "Email hoặc Mã sinh viên đã tồn tại trên hệ thống!" });

            return Ok(new { message = "Đăng ký tài khoản thành công!" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { message = "Logged out successfully" });
        }
    }
}