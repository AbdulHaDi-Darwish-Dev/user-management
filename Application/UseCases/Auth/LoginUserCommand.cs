using MediatR;
using Application.DTOs;
using BuildingBlocks.Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.UseCases.Auth
{
    public sealed record LoginUserCommand(
        [Required(ErrorMessage = "Email or username is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Identifier must be between 3 and 100 characters.")]
        string Identifier,

        [Required(ErrorMessage = "Password is required.")]
        string Password)
        : IRequest<OutputResult<LoginResponseDto>>;
}