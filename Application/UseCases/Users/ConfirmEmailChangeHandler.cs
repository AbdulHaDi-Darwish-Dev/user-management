using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.Interfaces;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class ConfirmEmailChangeHandler
    : BaseHandler<ConfirmEmailChangeCommand, bool>,
      IRequestHandler<ConfirmEmailChangeCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly ISecurityCodeService _otpService;

        private readonly ILogger<ConfirmEmailChangeHandler> _logger;

        public ConfirmEmailChangeHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ISecurityCodeService otpService,
            ILogger<ConfirmEmailChangeHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(
            ConfirmEmailChangeCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(ConfirmEmailChangeHandler), async _ =>
            {
                try
                {
                    var currentUserId = ID.From(_currentUser.UserId);
                    _logger.LogInformation("Email change confirmation initiated for user: {UserId}", currentUserId.Value);

                    var userResult = await _unitOfWork.Users
                        .GetUserForChangeEmailAsync(u => u.Id == currentUserId);

                    if (!userResult.Success || userResult.Result is null)
                    {
                        _logger.LogWarning("User not found for email change confirmation: {UserId}", currentUserId.Value);
                        return OutputResult<bool>.Fail(
                            "User not found",
                            ErrorCodes.NotFound);
                    }

                    var user = userResult.Result;
                    _logger.LogDebug("User retrieved successfully for email change confirmation: {UserId}", currentUserId.Value);

                    bool isValid = false;
                    Email? newEmail = null;

                    _logger.LogDebug("Verifying email change using verification type: {VerificationType}", request.Type);

                    switch (request.Type)
                    {
                        case EmailChangeVerificationType.Otp:
                            {
                                _logger.LogDebug("Verifying OTP for email change: {UserId}", currentUserId.Value);
                                var result = await _otpService
                                    .VerifyEmailChangeOtpAsync(user, request.Value);

                                isValid = result.IsValid;
                                newEmail = result.NewEmail;
                                break;
                            }

                        case EmailChangeVerificationType.Token:
                            {
                                _logger.LogDebug("Verifying token for email change: {UserId}", currentUserId.Value);
                                var result = await _otpService
                                    .VerifyEmailChangeTokenAsync(request.Value);

                                isValid = result.IsValid;
                                newEmail = result.NewEmail;

                                break;
                            }
                    }

                    if (!isValid)
                    {
                        _logger.LogWarning("Invalid or expired email change verification for user: {UserId}", currentUserId.Value);
                        return OutputResult<bool>.Fail(
                            "Invalid or expired verification.",
                            ErrorCodes.InvalidInput);
                    }

                    _logger.LogDebug("Email change verification passed for user: {UserId}", currentUserId.Value);

                    // 🔐 تحقق إضافي لو صار الإيميل مستخدم خلال الوقت
                    _logger.LogDebug("Checking if new email is still available: {NewEmail}", newEmail?.Value);
                    var exists = await _unitOfWork.Users
                        .ExistsAsync(u => u.Email == newEmail && u.Id != user.Id);

                    if (exists.Success && exists.Result)
                    {
                        _logger.LogWarning("Email already in use during confirmation: {NewEmail}", newEmail.Value);
                        return OutputResult<bool>.Fail(
                            "Email is already in use.",
                            ErrorCodes.Conflict);
                    }

                    _logger.LogDebug("Email availability check passed for user: {UserId}", currentUserId.Value);

                    // 🔥 التغيير الحقيقي
                    user.ChangeEmail(newEmail);

                    // لأن الإيميل الجديد verified عبر OTP/Token
                    user.VerifyEmail();
                    _logger.LogDebug("Email updated and verified for user: {UserId}", currentUserId.Value);

                    await _unitOfWork.CommitAsync();
                    _logger.LogInformation("Database changes committed for email change - user: {UserId}", currentUserId.Value);

                    _logger.LogInformation("Email successfully changed and verified for user: {UserId}", currentUserId.Value);
                    return OutputResult<bool>.Ok(true);
                }
                catch (Exception ex)
                {
                    var currentUserId = ID.From(_currentUser.UserId);
                    _logger.LogError(ex, "An error occurred during email change confirmation for user: {UserId}", currentUserId.Value);
                    throw;
                }
            });
        }
    }
}