using Brud_Application.Server.Models.DTOs;
using Brud_Application.Server.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Brud_Application.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var response = await _authService.RegisterAsync(registerDto);
            return Ok(response);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var response = await _authService.LoginAsync(loginDto);
                return Ok(response);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Login error: {ex}");
                return StatusCode(500, new { message = "An error occurred during login." });
            }
        }
        [HttpGet("activate")]
        public async Task<IActionResult> Activate([FromQuery] string token)
        {
            var response = await _authService.ActivateAccountAsync(token);
            return Ok(response);
        }
        [HttpPost("request-password-reset")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] EmailDto emailDto)
        {
            var response = await _authService.RequestPasswordResetAsync(emailDto.Email);
            return Ok(response);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            var response = await _authService.ResetPasswordAsync(resetPasswordDto.Email, resetPasswordDto.Otp, resetPasswordDto.NewPassword);
            return Ok(response);
        }
    }
}