using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    public sealed record VerifyEmailByOtpCommand(string Email, string Code)
        : IRequest<OutputResult<bool>>;
}