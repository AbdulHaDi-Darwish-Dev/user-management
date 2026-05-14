using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class AssignPermissionsDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "At least one permission ID must be provided.")]
        public List<string> PermissionIds { get; set; } = new List<string>();
    }
}