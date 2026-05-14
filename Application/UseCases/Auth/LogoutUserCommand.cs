using MediatR;
using BuildingBlocks.Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.UseCases.Auth
{
    public sealed record LogoutUserCommand(
        [Required(ErrorMessage = "Refresh token is required for logout.")]
        [StringLength(int.MaxValue, MinimumLength = 30, ErrorMessage = "Refresh token format is invalid.")]
        string RefreshToken)
        : IRequest<OutputResult<bool>>;
}