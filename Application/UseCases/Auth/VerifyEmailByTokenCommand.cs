using Shared;
using MediatR;

namespace Application.UseCases.Auth
{
    public sealed record VerifyEmailByTokenCommand(string Token)
        : IRequest<OutputResult<bool>>;
}