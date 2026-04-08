using Shared;
using MediatR;
using Application.DTOs;

namespace Application.UseCases.Permission
{
    public sealed record GetPermissionsQuery()
        : IRequest<OutputResult<ICollection<PermissionDto>>>;
}