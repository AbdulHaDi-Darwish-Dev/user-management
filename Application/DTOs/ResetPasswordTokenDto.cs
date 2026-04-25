namespace Application.DTOs
{
    public sealed class ResetPasswordTokenDto
    {
        public string Token { get; set; }
        public string NewPassword { get; set; }
    }
}