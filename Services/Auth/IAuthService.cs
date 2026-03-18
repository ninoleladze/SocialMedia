using SocialMedia.Common;
using SocialMedia.DTOs.Auth;


namespace SocialMedia.Services.Auth
{
    public interface IAuthService
    {
        Task<Result<string>> RegisterAsync(RegisterDto dto);
        Task<Result<string>> VerifyAsync(VerifyDto dto);
        Task<Result<string>> LoginAsync(LoginDto dto);
    }
}
