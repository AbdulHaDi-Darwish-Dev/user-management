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
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
        [RegularExpression(ValidationPatterns.StrongPassword, ErrorMessage = ValidationMessages.StrongPassword)]
        string Password)
        : IRequest<OutputResult<LoginResponseDto>>;
}