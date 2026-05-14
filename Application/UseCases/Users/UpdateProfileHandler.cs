using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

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
                try
                {
                    var currentUserId = ID.From(_currentUser.UserId);
                    _logger.LogInformation("Profile update attempt started for user: {UserId}", currentUserId.Value);

                    var userResult = await _unitOfWork.Users
                        .GetTrackingWithoutRolesAsync(u => u.Id == currentUserId);

                    if (!userResult.Success || userResult.Result is null)
                    {
                        _logger.LogWarning("User not found for profile update: {UserId}", currentUserId.Value);
                        return OutputResult<bool>.Fail(
                            "User not found",
                            ErrorCodes.NotFound);
                    }

                    var user = userResult.Result;
                    _logger.LogDebug("User retrieved successfully for profile update: {UserId}", currentUserId.Value);

                    var newUsername = new Username(request.Data.Username);

                    _logger.LogDebug("Checking if new username is available: {NewUsername}", request.Data.Username);

                    var exists = await _unitOfWork.Users.ExistsAsync(
                            u => u.Username == newUsername && u.Id != user.Id);

                    if (exists.Success && exists.Result)
                    {
                        _logger.LogWarning("Username update failed - username already taken: {Username}", request.Data.Username);
                        return OutputResult<bool>.Fail(
                            "Username is already taken.",
                            ErrorCodes.Conflict);
                    }

                    _logger.LogDebug("Username availability check passed for user: {UserId}", currentUserId.Value);

                    // 🧠 handles actual update
                    user.ChangeUsername(newUsername);
                    _logger.LogDebug("Username changed for user: {UserId}, new username: {NewUsername}", currentUserId.Value, request.Data.Username);

                    await _unitOfWork.CommitAsync();
                    _logger.LogInformation("Database changes committed for profile update - user: {UserId}", currentUserId.Value);

                    _logger.LogInformation("Profile successfully updated for user: {UserId}", currentUserId.Value);
                    return OutputResult<bool>.Ok(true);
                }
                catch (Exception ex)
                {
                    var currentUserId = ID.From(_currentUser.UserId);
                    _logger.LogError(ex, "An error occurred during profile update for user: {UserId}", currentUserId.Value);
                    throw;
                }
            });
        }
    }
}