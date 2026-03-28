using Shared;
using MediatR;
using Application.DTOs;

namespace Application.UseCases.Roles
{
    public sealed record GetRolesQuery()
        : IRequest<OutputResult<ICollection<RoleDto>>>;
}