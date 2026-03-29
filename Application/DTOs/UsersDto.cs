namespace Application.DTOs
{
    public sealed class UsersDto
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string[] RoleName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}