namespace Application.DTOs
{
    public sealed class RemovePermissionsDto
    {
        public List<string> PermissionIds { get; set; } = new();
    }
}