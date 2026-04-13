namespace Application.DTOs
{
    public sealed class VerifyEmailOtpDto
    {
        public string Email { get; set; }
        public string Code { get; set; }
    }
}