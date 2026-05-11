using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Services.Security;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public class ResetPasswordByOtpHandler
    : BaseHandler<ResetPasswordByOtpCommand, bool>,
      IRequestHandler<ResetPasswordByOtpCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;
        private readonly IPasswordHasher _passwordHasher;

        private readonly ILogger<ResetPasswordByOtpHandler> _logger;

        public ResetPasswordByOtpHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService,
            IPasswordHasher passwordHasher,
            ILogger<ResetPasswordByOtpHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
            _passwordHasher = passwordHasher;
        }

        public async Task<OutputResult<bool>> Handle(ResetPasswordByOtpCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(ResetPasswordByOtpHandler), async _ =>
            {
                var email = new Email(request.Email);

                var isValid = await _otpService.VerifyOtpAsync(email.Value, request.Otp);

                if (!isValid)
                {
                    _logger.LogWarning("Invalid or expired OTP for password reset: {Email}", request.Email);
                    return OutputResult<bool>.Fail("Invalid or expired OTP", ErrorCodes.InvalidToken);
                }

                var userResult = await _unitOfWork.Users
                    .GetUserForResetPasswordAsync(u => u.Email == email);

                if (!userResult.Success || userResult.Result == null)
                {
                    _logger.LogWarning("User not found for password reset: {Email}", request.Email);
                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                }

                var user = userResult.Result;

                var passwordHash = new PasswordHash(
                    _passwordHasher.Hash(request.NewPassword));

                user.ChangePassword(passwordHash);

                var refreshTokensResult = await _unitOfWork.RefreshTokens
                    .GetActiveTokensAsync(r => r.UserId == user.Id && !r.IsRevoked);

                if (refreshTokensResult.Success && refreshTokensResult.Result != null)
                {
                    var tokenCount = refreshTokensResult.Result.Count();
                    foreach (var token in refreshTokensResult.Result)
                    {
                        token.Revoke();
                    }
                    _logger.LogDebug("{TokenCount} active sessions revoked during password reset for user: {UserId}", tokenCount, user.Id.Value);
                }

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}