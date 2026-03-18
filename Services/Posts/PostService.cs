using Microsoft.EntityFrameworkCore;
using SocialMedia.Common;
using SocialMedia.Data;
using SocialMedia.DTOs.Post;
using SocialMedia.Models;

namespace SocialMedia.Services.Posts
{
    public class PostService : IPostService
    {
        private readonly DataContext _db;

        public PostService(DataContext db)
        {
            _db = db;
        }

        public async Task<List<Post>> GetAllAsync()
        {
            return await _db.Posts
                .Where(p => !p.IsDeleted)
                .Include(p => p.User)
                .ToListAsync();
        }

        public async Task<Result<Post>> GetByIdAsync(int id)
        {
            var post = await _db.Posts
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (post == null)
                return Result<Post>.NotFound("Post not found.");

            return Result<Post>.Ok(post);
        }

        public async Task<Post> CreateAsync(CreatePostDto dto, int userId)
        {
            var post = new Post
            {
                Title = dto.Title,
                Content = dto.Content,
                ImageUrl = dto.ImageUrl,
                UserId = userId,
            };

            _db.Posts.Add(post);
            await _db.SaveChangesAsync();

            return post;
        }

        public async Task<Result<Post>> UpdateAsync(int id, UpdatePostDto dto, int userId)
        {
            var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (post == null)
                return Result<Post>.NotFound("Post not found.");

            if (post.UserId != userId)
                return Result<Post>.BadRequest("You can only edit your own posts.");

            if (dto.Title != null) post.Title = dto.Title;
            if (dto.Content != null) post.Content = dto.Content;
            if (dto.ImageUrl != null) post.ImageUrl = dto.ImageUrl;
            post.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Result<Post>.Ok(post);
        }

        public async Task<Result<bool>> DeleteAsync(int id, int userId)
        {
            var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (post == null)
                return Result<bool>.NotFound("Post not found.");

            if (post.UserId != userId)
                return Result<bool>.BadRequest("You can only delete your own posts.");

            post.IsDeleted = true;
            post.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Result<bool>.Ok(true);
        }
    }
}
