using MediatR;
using Application.DTOs;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record GetUserQuery(string Id)
        : IRequest<OutputResult<UserDto>>;
}