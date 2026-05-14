using BuildingBlocks.Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class ChangePasswordDto
    {
        [Required(ErrorMessage = "Current password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters.")]
        public string CurrentPassword { get; set; }


        [Required(ErrorMessage = "New password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "New password must be between 8 and 100 characters.")]
        [RegularExpression(ValidationPatterns.StrongPassword, ErrorMessage = ValidationMessages.StrongPassword)]
        public string NewPassword { get; set; }
    }
}