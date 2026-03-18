using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.DTOs.Post;
using SocialMedia.Services.Posts;
using System.Security.Claims;

namespace SocialMedia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostController : ControllerBase
    {
        private readonly IPostService _posts;

        public PostController(IPostService posts)
        {
            _posts = posts;
        }

        /// <summary>Get all posts.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var posts = await _posts.GetAllAsync();
            return Ok(posts);
        }

        /// <summary>Get a single post by ID.</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _posts.GetByIdAsync(id);
            return StatusCode(result.Status, result.Value ?? (object)result.Message!);
        }

        /// <summary>Create a new post. Requires authentication.</summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePostDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var post = await _posts.CreateAsync(dto, userId);
            return Ok(post);
        }

        /// <summary>Update your own post. Requires authentication.</summary>
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePostDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _posts.UpdateAsync(id, dto, userId);
            return StatusCode(result.Status, result.Value ?? (object)result.Message!);
        }

        /// <summary>Soft-delete your own post. Requires authentication.</summary>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _posts.DeleteAsync(id, userId);
            return StatusCode(result.Status, result.Value ? "Deleted." : result.Message!);
        }
    }
}
