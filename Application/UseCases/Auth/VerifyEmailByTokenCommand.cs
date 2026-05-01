using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    public sealed record VerifyEmailByTokenCommand(string Token)
        : IRequest<OutputResult<bool>>;
}