using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed record ForgotPasswordDto(
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 100 characters.")]
        string Email);
}