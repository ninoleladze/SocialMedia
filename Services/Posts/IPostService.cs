using SocialMedia.Common;
using SocialMedia.DTOs.Post;
using SocialMedia.Models;

namespace SocialMedia.Services.Posts
{
    public interface IPostService
    {
        Task<List<Post>> GetAllAsync();
        Task<Result<Post>> GetByIdAsync(int id);
        Task<Post> CreateAsync(CreatePostDto dto, int userId);
        Task<Result<Post>> UpdateAsync(int id, UpdatePostDto dto, int userId);
        Task<Result<bool>> DeleteAsync(int id, int userId);
    }
}
