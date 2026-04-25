namespace Application.DTOs
{
    public sealed class ResetPasswordOtpDto
    {
        public string Email { get; set; }
        public string Otp { get; set; }
        public string NewPassword { get; set; }
    }
}