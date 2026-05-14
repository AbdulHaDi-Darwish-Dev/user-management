using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class UpdateProfileDto
    {
        [Required(ErrorMessage = "New username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Username can only contain letters, numbers, hyphens, and underscores.")]
        public string Username { get; set; }
    }
}