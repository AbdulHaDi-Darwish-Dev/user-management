using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class RemoveRolesFromUserDto
    {
        [Required(ErrorMessage = "At least one role ID must be provided.")]
        [MinLength(1, ErrorMessage = "Role IDs list cannot be empty.")]
        public List<string> RoleIds { get; set; }
    }
}