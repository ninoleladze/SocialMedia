using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SocialMedia.DTOs.Auth;
using SocialMedia.Services.Auth;

namespace SocialMedia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        /// <summary>Register a new user. Returns a JWT token on success.</summary>
        [EnableRateLimiting("register")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _auth.RegisterAsync(dto);
            return StatusCode(result.Status, result.Value ?? (object)result.Message!);
        }

        /// <summary>Verify email with the 6-digit code sent during registration. Returns a JWT token on success.</summary>
        [HttpPost("verify")]
        public async Task<IActionResult> Verify([FromBody] VerifyDto dto)
        {
            var result = await _auth.VerifyAsync(dto);
            return StatusCode(result.Status, result.Value ?? (object)result.Message!);
        }

        /// <summary>Login with email and password. Returns a JWT token on success.</summary>
        [EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _auth.LoginAsync(dto);
            return StatusCode(result.Status, result.Value ?? (object)result.Message!);
        }
    }
}
