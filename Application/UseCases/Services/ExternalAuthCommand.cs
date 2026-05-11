using MediatR;
using Domain.Entities;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Services
{
    public sealed record ExternalAuthCommand(string Provider, string Token)
        : IRequest<OutputResult<User>>;
}