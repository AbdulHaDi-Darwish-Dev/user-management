namespace Application.DTOs
{
    public sealed class LoginResponseDto
    {
        public bool RequiresVerification { get; set; }
        public string? Message { get; set; }

        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }
}