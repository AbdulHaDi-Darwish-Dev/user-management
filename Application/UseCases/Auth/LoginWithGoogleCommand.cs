using MediatR;
using Application.DTOs;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    public sealed record LoginWithGoogleCommand(string Token)
        : IRequest<OutputResult<LoginResponseDto>>;
}