namespace Application.DTOs
{
    public sealed class UserDto
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string[] RoleName { get; set; }
        public string[] Permissions { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}