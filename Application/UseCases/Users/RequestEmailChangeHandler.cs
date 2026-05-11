using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Application.Services.Security;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public class RequestEmailChangeHandler
    : BaseHandler<RequestEmailChangeCommand, bool>,
      IRequestHandler<RequestEmailChangeCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ISecurityCodeService _otpService;

        private readonly ILogger<RequestEmailChangeHandler> _logger;

        public RequestEmailChangeHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            IPasswordHasher passwordHasher,
            ISecurityCodeService otpService,
            ILogger<RequestEmailChangeHandler> logger) : base(logger)
        {
            _logger = logger;
            _otpService = otpService;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _passwordHasher = passwordHasher;
        }

        public async Task<OutputResult<bool>> Handle(
            RequestEmailChangeCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(RequestEmailChangeHandler), async _ =>
            {
                var currentUserId = ID.From(_currentUser.UserId);

                // 1️⃣ جلب المستخدم الحالي
                var userResult = await _unitOfWork.Users
                    .GetUserForChangeEmailAsync(u => u.Id == currentUserId);

                if (!userResult.Success || userResult.Result == null)
                {
                    _logger.LogWarning("User not found for email change request: {UserId}", currentUserId.Value);
                    return OutputResult<bool>.Fail(
                        "User not found",
                        ErrorCodes.NotFound);
                }

                var user = userResult.Result;

                // 2️⃣ تحقق من كلمة المرور الحالية
                var isValidPassword = _passwordHasher.Verify(
                    request.CurrentPassword,
                    user.PasswordHash.Value);

                if (!isValidPassword)
                {
                    _logger.LogWarning("Password verification failed for email change request: {UserId}", currentUserId.Value);
                    return OutputResult<bool>.Fail(
                        "Current password is incorrect",
                        ErrorCodes.InvalidCredentials);
                }

                // 3️⃣ منع نفس الإيميل
                var newEmail = new Email(request.NewEmail);

                if (user.Email == newEmail)
                {
                    _logger.LogWarning("Email change requested with same email: {UserId}", currentUserId.Value);
                    return OutputResult<bool>.Fail(
                        "New email must be different",
                        ErrorCodes.InvalidInput);
                }

                // 4️⃣ تحقق من uniqueness
                var existingUser = await _unitOfWork.Users
                    .ExistsAsync(u => u.Email == newEmail);

                if (existingUser.Success && existingUser.Result)
                {
                    _logger.LogWarning("Email change failed - email already in use: {Email}", request.NewEmail);
                    return OutputResult<bool>.Fail(
                        "Email is already in use",
                        ErrorCodes.Conflict);
                }

                // 5️⃣ إرسال verification للإيميل الجديد
                try
                {
                    switch (request.TypeVerification)
                    {
                        case EmailChangeVerificationType.Otp:
                            await _otpService.GenerateAndSendEmailChangeVerificationOtpAsync(user, newEmail);
                            break;

                        case EmailChangeVerificationType.Token:
                            await _otpService.GenerateAndSendEmailChangeVerificationUrlAsync(user, newEmail);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending email change verification: {UserId}", currentUserId.Value);
                }

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}