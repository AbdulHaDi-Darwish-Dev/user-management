using BuildingBlocks.Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class ResetPasswordTokenDto
    {
        [Required(ErrorMessage = "token is required.")]
        [StringLength(int.MaxValue, MinimumLength = 30, ErrorMessage = "token format is invalid.")]
        public string Token { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters.")]
        [RegularExpression(ValidationPatterns.StrongPassword, ErrorMessage = ValidationMessages.StrongPassword)]
        public string NewPassword { get; set; }
    }
}