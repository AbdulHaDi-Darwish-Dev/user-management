using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed record CreateRoleDto(
        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Role name must be between 3 and 100 characters.")]
        string Name,

        [Required(ErrorMessage = "Role level is required.")]
        [Range(1, 199, ErrorMessage = "Role level must be between 1 and 199.")]
        int Level);
}