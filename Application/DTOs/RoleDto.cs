namespace Application.DTOs
{
    public sealed class RoleDto
    {
        public string Id { get; set; }
        public string RoleName { get; set; }
        public string[] Permissions { get; set; }
    }
}