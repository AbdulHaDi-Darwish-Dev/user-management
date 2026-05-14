using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class RemovePermissionsDto
    {
        [Required(ErrorMessage = "At least one permission ID must be provided.")]
        [MinLength(1, ErrorMessage = "Permission IDs list cannot be empty.")]
        public List<string> PermissionIds { get; set; } = new();
    }
}