using MediatR;
using Application.DTOs;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record GetAllUsersQuery()
        : IRequest<OutputResult<ICollection<UsersDto>>>;
}