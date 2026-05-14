using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public sealed class LoginWithGoogleDto
{
    [Required(ErrorMessage = "token is required.")]
    [StringLength(int.MaxValue, MinimumLength = 30, ErrorMessage = "token format is invalid.")]
    public string Token { get; set; }
}