namespace Application.DTOs
{
    public class RequestEmailChangeDto
    {
        public string CurrentPassword { get; set; }
        public string NewEmail { get; set; }
    }
}