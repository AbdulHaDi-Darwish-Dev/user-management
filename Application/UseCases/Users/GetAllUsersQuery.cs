using Shared;
using MediatR;
using Application.DTOs;

namespace Application.UseCases.Users
{
    public sealed record GetAllUsersQuery()
        : IRequest<OutputResult<ICollection<UsersDto>>>;
}