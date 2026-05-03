using MediatR;
using Application.DTOs;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Permission
{
    public sealed class GetPermissionsHandler
        : BaseHandler<GetPermissionsQuery, ICollection<PermissionDto>>,
          IRequestHandler<GetPermissionsQuery, OutputResult<ICollection<PermissionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<GetPermissionsHandler> _logger;

        public GetPermissionsHandler(
            IUnitOfWork unitOfWork,
            ILogger<GetPermissionsHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<OutputResult<ICollection<PermissionDto>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(GetPermissionsHandler), async q =>
            {
                var permissionsResult = await _unitOfWork.Permissions.GetAllAsync();

                if (!permissionsResult.Success)
                    return OutputResult<ICollection<PermissionDto>>.Fail("Could not fetch permissions");

                var permissionsDto = permissionsResult.Result
                    .Select(r =>
                        new PermissionDto
                        {
                            Id = r.Id.Value,
                            PermissionName = r.PermissionName.Value,
                        })
                    .ToList();

                return OutputResult<ICollection<PermissionDto>>.Ok(permissionsDto);
            });
        }
    }
}