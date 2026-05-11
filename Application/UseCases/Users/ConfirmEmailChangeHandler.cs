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
                var currentUserId = ID.From(_currentUser.UserId);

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

                bool isValid = false;
                Email? newEmail = null;

                switch (request.Type)
                {
                    case EmailChangeVerificationType.Otp:
                        {
                            var result = await _otpService
                                .VerifyEmailChangeOtpAsync(user, request.Value);

                            isValid = result.IsValid;
                            newEmail = result.NewEmail;
                            break;
                        }

                    case EmailChangeVerificationType.Token:
                        {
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

                // 🔐 تحقق إضافي لو صار الإيميل مستخدم خلال الوقت
                var exists = await _unitOfWork.Users
                    .ExistsAsync(u => u.Email == newEmail && u.Id != user.Id);

                if (exists.Success && exists.Result)
                {
                    _logger.LogWarning("Email already in use during confirmation: {NewEmail}", newEmail.Value);
                    return OutputResult<bool>.Fail(
                        "Email is already in use.",
                        ErrorCodes.Conflict);
                }

                // 🔥 التغيير الحقيقي
                user.ChangeEmail(newEmail);

                // لأن الإيميل الجديد verified عبر OTP/Token
                user.VerifyEmail();
                _logger.LogDebug("Email successfully changed for user: {UserId}", currentUserId.Value);

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}