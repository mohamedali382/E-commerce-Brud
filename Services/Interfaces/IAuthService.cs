using Brud_Application.Server.Models.DTOs;
using System.Threading.Tasks;

namespace Brud_Application.Server.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<AuthResponseDto> ActivateAccountAsync(string token);
        Task<AuthResponseDto> RequestPasswordResetAsync(string email);
        Task<AuthResponseDto> ResetPasswordAsync(string email, string otp, string newPassword);
    }
}