using Shared;
using MediatR;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Common.Interfaces;

namespace Application.UseCases.Users
{
    public sealed class GetUserQueryHandler
        : BaseHandler<GetUserQuery, UserDto>,
          IRequestHandler<GetUserQuery, OutputResult<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;

        public GetUserQueryHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<OutputResult<UserDto>> Handle(
            GetUserQuery request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async q =>
            {
                var targetUserId = ID.From(q.Id);
                var currentUserId = ID.From(_currentUser.UserId);
                var roleName = new RoleName(_currentUser.Role);

                var usersResult = await _unitOfWork.Users.GetAsync(u => u.Id == targetUserId);
                if (!usersResult.Success)
                    return OutputResult<UserDto>.Fail("User not found", ErrorCodes.UserNotFound);

                var user = usersResult.Result;

                // Ownership check
                if (!user.IsOwnedBy(currentUserId) && !roleName.IsElevated())
                    return OutputResult<UserDto>.Fail("Forbidden", ErrorCodes.Forbidden);

                var userDto = new UserDto
                {
                    Id = user.Id.Value,
                    Username = user.Username.Value,
                    RoleName = user.Role.RoleName.Value,
                    CreatedAt = user.CreatedAt
                };

                return OutputResult<UserDto>.Ok(userDto);
            });
        }
    }
}