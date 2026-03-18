using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SocialMedia.Common;
using SocialMedia.Data;
using SocialMedia.DTOs.Auth;
using SocialMedia.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SocialMedia.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly DataContext _db;
        private readonly IConfiguration _config;
        private readonly SmtpService _smtp;

        public AuthService(DataContext db, IConfiguration config, SmtpService smtp)
        {
            _db = db;
            _config = config;
            _smtp = smtp;
        }

        public async Task<Result<string>> RegisterAsync(RegisterDto dto)
        {
            var exists = await _db.Users.AnyAsync(u => u.Email == dto.Email && !u.IsDeleted);
            if (exists)
                return Result<string>.BadRequest("Email is already in use.");

            var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

            try
            {
                await _smtp.SendEmailAsync(
                    "Verify your email",
                    $"Hi {dto.FirstName}, your verification code is: {code}",
                    dto.Email);
            }
            catch
            {
                return Result<string>.BadRequest("Could not send verification email. Please check your email address.");
            }

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsVerified = false,
                VerificationCode = code,
                VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15),
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Result<string>.Ok("Registration successful. Please check your email for the verification code.");
        }

        public async Task<Result<string>> VerifyAsync(VerifyDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email && !u.IsDeleted);
            if (user == null)
                return Result<string>.NotFound("User not found.");

            if (user.IsVerified)
                return Result<string>.BadRequest("Account is already verified.");

            if (user.VerificationCodeExpiresAt < DateTime.UtcNow)
                return Result<string>.BadRequest("Verification code has expired.");

            if (user.VerificationCode != dto.Code)
                return Result<string>.BadRequest("Invalid verification code.");

            user.IsVerified = true;
            user.VerificationCode = null;
            user.VerificationCodeExpiresAt = null;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Result<string>.Ok(CreateAccessToken(user));
        }

        public async Task<Result<string>> LoginAsync(LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email && !u.IsDeleted);
            if (user == null)
                return Result<string>.BadRequest("Invalid email or password.");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                return Result<string>.BadRequest("Invalid email or password.");

            if (!user.IsVerified)
                return Result<string>.BadRequest("Please verify your email before logging in.");

            return Result<string>.Ok(CreateAccessToken(user));
        }

        private string CreateAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new(ClaimTypes.Email, user.Email),
                new("firstName", user.FirstName),
                new("lastName", user.LastName),
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
