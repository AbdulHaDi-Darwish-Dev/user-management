using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public sealed class RemovePermissionDto
    {
        [Required(ErrorMessage = "Permission ID is required.")]
        [StringLength(26, MinimumLength = 26, ErrorMessage = "Permission ID must be a valid ULID format.")]
        public string PermissionId { get; set; }
    }
}