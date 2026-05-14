using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class RequestEmailChangeDto
    {
        [Required(ErrorMessage = "Current password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 8 and 100 characters.")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "New email address is required.")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 100 characters.")]
        public string NewEmail { get; set; }
    }
}