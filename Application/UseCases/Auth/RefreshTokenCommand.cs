using Shared;
using MediatR;
using Application.DTOs;

namespace Application.UseCases.Auth
{
    public sealed record RefreshTokenCommand(string RefreshToken)
        : IRequest<OutputResult<LoginResponseDto>>;
}