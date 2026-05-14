using MediatR;
using Application.DTOs;
using BuildingBlocks.Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.UseCases.Auth
{
    public sealed record RefreshTokenCommand(
        [Required(ErrorMessage = "Refresh token is required.")]
        [StringLength(int.MaxValue, MinimumLength = 30, ErrorMessage = "Refresh token format is invalid.")]
        string RefreshToken)
        : IRequest<OutputResult<RefreshTokenDto>>;
}