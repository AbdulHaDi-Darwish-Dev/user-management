namespace Application.DTOs
{
    public sealed class AssignPermissionsDto
    {
        public List<string> PermissionIds { get; set; } = new List<string>();
    }
}