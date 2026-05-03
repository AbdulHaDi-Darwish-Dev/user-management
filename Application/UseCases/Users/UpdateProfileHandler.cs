using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Users
{
    public sealed class UpdateProfileHandler
        : BaseHandler<UpdateProfileCommand, bool>,
          IRequestHandler<UpdateProfileCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUser _currentUser;

        private readonly ILogger<UpdateProfileHandler> _logger;

        public UpdateProfileHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ILogger<UpdateProfileHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }

        public async Task<OutputResult<bool>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(UpdateProfileHandler), async _ =>
            {
                var currentUserId = ID.From(_currentUser.UserId);

                var userResult = await _unitOfWork.Users
                    .GetTrackingWithoutRolesAsync(u => u.Id == currentUserId);

                if (!userResult.Success || userResult.Result is null)
                    return OutputResult<bool>.Fail(
                        "User not found",
                        ErrorCodes.NotFound);

                var user = userResult.Result;

                var newUsername = new Username(request.Data.Username);

                var exists = await _unitOfWork.Users.ExistsAsync(
                        u => u.Username == newUsername && u.Id != user.Id);

                if (exists.Success && exists.Result)
                    return OutputResult<bool>.Fail(
                        "Username is already taken.",
                        ErrorCodes.Conflict);

                // 🧠 handles actual update
                user.ChangeUsername(newUsername);

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}