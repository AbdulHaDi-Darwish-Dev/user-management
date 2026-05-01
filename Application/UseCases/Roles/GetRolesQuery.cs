using BuildingBlocks.Shared.Core;
using MediatR;
using Application.DTOs;

namespace Application.UseCases.Roles
{
    public sealed record GetPermissionsQuery()
        : IRequest<OutputResult<ICollection<RoleDto>>>;
}