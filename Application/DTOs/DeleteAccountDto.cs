using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class DeleteAccountDto
    {
        [Required(ErrorMessage = "User ID is required.")]
        [StringLength(26, MinimumLength = 26, ErrorMessage = "User ID must be a valid ULID format.")]
        public string UserId { get; set; }
    }
}