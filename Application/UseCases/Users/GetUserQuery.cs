using Shared;
using MediatR;
using Application.DTOs;

namespace Application.UseCases.Users
{
    public sealed record GetUserQuery(string Id)
        : IRequest<OutputResult<UserDto>>;
}