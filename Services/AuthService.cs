using Brud_Application.Server.Data;
using Brud_Application.Server.Models.DTOs;
using Brud_Application.Server.Models.Entities;
using Brud_Application.Server.Services.Interfaces;
using Brud_Application.Server.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Brud_Application.Server.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(ApplicationDbContext context, IEmailService emailService, IConfiguration configuration, ILogger<AuthService> logger)
        {
            _context = context;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            if (string.IsNullOrWhiteSpace(registerDto.Fname) ||
                string.IsNullOrWhiteSpace(registerDto.Lname) ||
                string.IsNullOrWhiteSpace(registerDto.Username) ||
                string.IsNullOrWhiteSpace(registerDto.Email) ||
                string.IsNullOrWhiteSpace(registerDto.Password))
            {
                throw new ArgumentException("First name, last name, username, email, and password are required.");
            }


            var existingUser = await GetByEmailAsync(registerDto.Email);
            if (existingUser != null && existingUser.Role == "Registered")
            {
                throw new ArgumentException("Email is already registered.");
            }

            var existingAccount = await GetByUsernameAsync(registerDto.Username);
            if (existingAccount != null )
            {
                throw new ArgumentException("Username is already taken.");
            }

            var user = new Users
            {
                Fname = registerDto.Fname,
                Lname = registerDto.Lname,
                Email = registerDto.Email,
                Phone_number = registerDto.Phone_number ?? string.Empty,
                Address = registerDto.Address ?? string.Empty,
                Role = "Registered"
            };

            var passwordHash = PasswordHasher.HashPassword(registerDto.Password);

            await AddUserAsync(user);

            var account = new Accounts
            {
                User_id = user.ID,
                Username = registerDto.Username,
                Password = passwordHash,
                ActivationToken = Guid.NewGuid().ToString(),
                IsActivated = false
            };

            await AddAccountAsync(account);
            await _context.SaveChangesAsync();

            var baseUrl = _configuration["AppUrl"];
            if (string.IsNullOrEmpty(baseUrl) || !Uri.TryCreate(baseUrl, UriKind.Absolute, out _))
            {
                baseUrl = "http://localhost:7112";
            }
            var activationLink = $"{baseUrl.TrimEnd('/')}/api/auth/activate?token={account.ActivationToken}";
            _logger?.LogInformation("Generated activation link: {ActivationLink}", activationLink);

            var body = $"<h1>Activate Your Account</h1><p>Click <a href='{activationLink}'>here</a> to activate your account.</p>";
            await _emailService.SendEmailAsync(registerDto.Email, "Account Activation", body);

            return new AuthResponseDto { Message = "Registration successful. Check your email to activate your account." };
        }

       public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var account = await GetByUsernameAsync(loginDto.Username);
            if (account == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, account.Password))
            {
                throw new ArgumentException("Invalid Username or Password");
            }
            if (!account.IsActivated)
            {
                throw new ArgumentException("Your Account is not active. check your email to activate your account");
            }
            var token = await GenerateJwtToken(account);
            return new AuthResponseDto { Token = token };
        }

        public async Task<AuthResponseDto> ActivateAccountAsync(string token)
        {
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.ActivationToken == token);
            if(account == null)
            {
                _logger?.LogWarning("No account found for token: {Token}", token);
                throw new ArgumentException("Invalid activation token");
            }
            _logger?.LogInformation("Account {AccountId} activated", account.ID);
            account.IsActivated = true;
            account.ActivationToken = string.Empty;
            await _context.SaveChangesAsync();

            return new AuthResponseDto { Message = "your Account was Activated successfully, you can login now!" };
        }

        public async Task<AuthResponseDto> RequestPasswordResetAsync(string email)
        {
            var user = await GetByEmailAsync(email);
            if(user == null)
            {
                throw new ArithmeticException("Invalid email");
            }
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.User_id == user.ID);
            if(account == null)
            {
                throw new ArithmeticException("Account not found");
            }

            var otp = new Random().Next(100000, 999999).ToString(); // 6-digit OTP
            account.Otp = otp;
            account.OtpExpiration = DateTime.UtcNow.AddMinutes(15); // OTP valid for 15 minutes
            await _context.SaveChangesAsync();

            var body = $"<h1>Password Reset OTP</h1><p>Your OTP is: <strong>{otp}</strong>. It expires in 15 minutes.</p>";
            await _emailService.SendEmailAsync(email, "Password Reset OTP", body);

            return new AuthResponseDto { Message = "OTP sent to your email. Check your inbox." };
        }

        public async Task<AuthResponseDto> ResetPasswordAsync(string email, string otp, string newPassword)
        {
            var user = await GetByEmailAsync(email);
            if (user == null) throw new ArgumentException("Email not found.");

            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.User_id == user.ID);
            if (account == null) throw new ArgumentException("Account not found.");

            if (account.Otp != otp || account.OtpExpiration == null || account.OtpExpiration < DateTime.UtcNow)
                throw new ArgumentException("Invalid or expired OTP.");

            account.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            account.Otp = string.Empty;
            account.OtpExpiration = null;

            await _context.SaveChangesAsync();

            return new AuthResponseDto { Message = "Password reset successful." };
        }

        private async Task<Users> GetUserById(int Id)
        {
            var user = await _context.Users.FindAsync(Id);
            if(user == null)
            {
                throw new InvalidOperationException("User is not found");
            }
            return user;
        }

        private async Task<Users> GetByEmailAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                throw new ArgumentException("user not found");
            }
            return user;
        }

        private async Task AddUserAsync(Users user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }


        private async Task<Accounts> GetByUsernameAsync(string username)
        {
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Username == username);
            if(account == null)
            {
                throw new ArgumentException("account was not found");
            }
            return account;
        }

        private async Task AddAccountAsync(Accounts account)
        {
            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }
        private async Task<string> GenerateJwtToken(Accounts account)
        {
            var user = await GetUserById(account.User_id);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.Role, user.Role) // Adjust based on role
            };
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}