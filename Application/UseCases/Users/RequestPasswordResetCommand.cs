using MediatR;
using BuildingBlocks.Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.UseCases.Users
{
    public enum TypeVerification { Otp, Token }

    public sealed record RequestPasswordResetCommand(
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 100 characters.")]
        string Email,

        [Required(ErrorMessage = "Verification type is required.")]
        TypeVerification TypeVerification)
        : IRequest<OutputResult<bool>>;
}