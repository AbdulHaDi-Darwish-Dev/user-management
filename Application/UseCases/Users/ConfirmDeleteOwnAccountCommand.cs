using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record ConfirmDeleteOwnAccountCommand(string Otp)
        : IRequest<OutputResult<bool>>;
}