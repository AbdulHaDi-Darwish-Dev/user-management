using Application.Common.ErrorsAndExceptionsHandler;
using Application.Common.Interfaces;
using Application.Repositories;
using Application.Services;
using BuildingBlocks.Shared.Core;
using Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Users
{
    public sealed class ConfirmDeleteOwnAccountHandler
        : BaseHandler<ConfirmDeleteOwnAccountCommand, bool>,
          IRequestHandler<ConfirmDeleteOwnAccountCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUser _currentUser;

        private readonly ISecurityCodeService _securityCodeService;

        private readonly ILogger<ConfirmDeleteOwnAccountHandler> _logger;

        public ConfirmDeleteOwnAccountHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ISecurityCodeService securityCodeService,
            ILogger<ConfirmDeleteOwnAccountHandler> logger) : base(logger)
        {
            _logger = logger;

            _unitOfWork = unitOfWork;

            _currentUser = currentUser;

            _securityCodeService = securityCodeService;
        }

        public async Task<OutputResult<bool>> Handle(ConfirmDeleteOwnAccountCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(ConfirmDeleteOwnAccountHandler), async _ =>
            {
                try
                {
                    var userId = ID.From(_currentUser.UserId);
                    _logger.LogInformation("Account deletion confirmation initiated for user: {UserId}", userId.Value);

                    var userResult = await _unitOfWork.Users.GetTrackingWithoutRolesAsync(u => u.Id == userId);

                    if (!userResult.Success || userResult.Result is null)
                    {
                        _logger.LogWarning("User not found during account deletion: {UserId}", userId.Value);
                        return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                    }

                    var user = userResult.Result;
                    _logger.LogDebug("User found for deletion confirmation: {UserId}", userId.Value);

                    if (user.IsDeleted)
                    {
                        _logger.LogInformation("User account already deleted: {UserId}", userId.Value);
                        return OutputResult<bool>.Ok(true);
                    }

                    _logger.LogDebug("Verifying account deletion OTP for user: {UserId}", userId.Value);
                    var isValid = await _securityCodeService.VerifyDeleteAccountOtpAsync(user.Email.Value, request.Otp);

                    if (!isValid)
                    {
                        _logger.LogWarning("Invalid OTP for account deletion: {UserId}", userId.Value);
                        return OutputResult<bool>.Fail("Invalid OTP", ErrorCodes.VerificationFailed);
                    }

                    _logger.LogDebug("OTP verified successfully for account deletion: {UserId}", userId.Value);

                    user.Delete();
                    _logger.LogDebug("User account marked as deleted in domain: {UserId}", userId.Value);

                    await _unitOfWork.CommitAsync();
                    _logger.LogInformation("Database changes committed for account deletion - user: {UserId}", userId.Value);

                    _logger.LogInformation("User account successfully deleted: {UserId}", userId.Value);
                    return OutputResult<bool>.Ok(true);
                }
                catch (Exception ex)
                {
                    var userId = ID.From(_currentUser.UserId);
                    _logger.LogError(ex, "An error occurred during account deletion confirmation for user: {UserId}", userId.Value);
                    throw;
                }
            });
        }
    }
}