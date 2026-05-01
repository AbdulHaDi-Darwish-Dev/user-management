using MediatR;
using Application.DTOs;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Permission
{
    public sealed record GetPermissionsQuery()
        : IRequest<OutputResult<ICollection<PermissionDto>>>;
}