using MediatR;
using Application.DTOs;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    public sealed record RefreshTokenCommand(string RefreshToken)
        : IRequest<OutputResult<RefreshTokenDto>>;
}