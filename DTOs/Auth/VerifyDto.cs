using System.ComponentModel.DataAnnotations;

namespace SocialMedia.DTOs.Auth
{
    public class VerifyDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Code { get; set; }
    }
}
