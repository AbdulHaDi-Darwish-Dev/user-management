using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record DeleteAccountByAdminCommand(string UserId)
        : IRequest<OutputResult<bool>>;
}