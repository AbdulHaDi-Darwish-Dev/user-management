namespace Application.DTOs
{
    public sealed class CreateUserDto
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string RoleId { get; set; }
    }
}