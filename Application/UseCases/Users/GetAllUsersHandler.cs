using MediatR;
using Application.DTOs;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class GetAllUsersHandler
        : BaseHandler<GetAllUsersQuery, ICollection<UsersDto>>,
          IRequestHandler<GetAllUsersQuery, OutputResult<ICollection<UsersDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<GetAllUsersHandler> _logger;

        public GetAllUsersHandler(
            IUnitOfWork unitOfWork,
            ILogger<GetAllUsersHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<OutputResult<ICollection<UsersDto>>> Handle(
            GetAllUsersQuery request,
            CancellationToken cancellationToken1)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(GetAllUsersHandler), async q =>
            {
                var usersResult = await _unitOfWork.Users.GetAllAsync();

                if (!usersResult.Success)
                {
                    _logger.LogWarning("Failed to fetch all users");
                    return OutputResult<ICollection<UsersDto>>.Fail("Could not fetch users", ErrorCodes.NotFound);
                }

                var usersDto = usersResult.Result
                    .Select(r =>
                            new UsersDto
                            {
                                Id = r.Id.Value,
                                Username = r.Username.Value,
                                RoleName = r.UserRoles.Select(ur => ur.Role.RoleName.Value).ToArray(),
                                CreatedAt = r.CreatedAt
                            })
                    .ToList();

                _logger.LogDebug("Retrieved {UserCount} users", usersDto.Count);
                return OutputResult<ICollection<UsersDto>>.Ok(usersDto);
            });
        }
    }
}