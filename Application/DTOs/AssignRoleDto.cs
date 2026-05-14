using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class AssignRoleDto
    {
        [Required(ErrorMessage = "Role ID is required.")]
        [StringLength(26, MinimumLength = 26, ErrorMessage = "Role ID must be a valid ULID format.")]
        public string RoleId { get; set; }
    }
}