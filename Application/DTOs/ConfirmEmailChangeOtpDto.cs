using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class ConfirmEmailChangeOtpDto
    {
        [Required(ErrorMessage = "OTP code is required.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be exactly 6 digits.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "OTP must contain only digits.")]
        public string Otp { get; set; }
    }
}