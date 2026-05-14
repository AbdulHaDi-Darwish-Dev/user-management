using MediatR;
using BuildingBlocks.Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.UseCases.Users
{
    public sealed record ResetPasswordByOtpCommand(
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 100 characters.")]
        string Email,

        [Required(ErrorMessage = "OTP code is required.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be exactly 6 digits.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "OTP must contain only digits.")]
        string Otp,

        [Required(ErrorMessage = "New password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "New password must be between 8 and 100 characters.")]
        [RegularExpression(ValidationPatterns.StrongPassword, ErrorMessage = ValidationMessages.StrongPassword)]
        string NewPassword)
        : IRequest<OutputResult<bool>>;
}