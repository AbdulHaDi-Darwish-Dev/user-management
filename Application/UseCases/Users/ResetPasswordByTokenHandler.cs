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
    public class ResetPasswordByTokenHandler
     : BaseHandler<ResetPasswordByTokenCommand, bool>,
       IRequestHandler<ResetPasswordByTokenCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;
        private readonly IPasswordHasher _passwordHasher;

        private readonly ILogger<ResetPasswordByTokenHandler> _logger;

        public ResetPasswordByTokenHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService,
            IPasswordHasher passwordHasher,
            ILogger<ResetPasswordByTokenHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
            _passwordHasher = passwordHasher;
        }

        public async Task<OutputResult<bool>> Handle(
            ResetPasswordByTokenCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(ResetPasswordByTokenHandler), async _ =>
            {
                // 1️⃣ تحقق من التوكن أولاً (Security gate)
                var tokenResult = await _otpService.VerifyTokenAsync(request.Token);

                if (!tokenResult.IsValid || tokenResult.UserId is null)
                {
                    _logger.LogWarning("Invalid or expired token provided for password reset");
                    return OutputResult<bool>.Fail("Invalid or expired token", ErrorCodes.InvalidToken);
                }

                // 2️⃣ جلب المستخدم مباشرة من الـ UserId (بدون email)
                var userResult = await _unitOfWork.Users
                    .GetUserForResetPasswordAsync(u => u.Id == tokenResult.UserId);

                if (!userResult.Success || userResult.Result == null)
                {
                    _logger.LogWarning("User not found for token-based password reset");
                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                }

                var user = userResult.Result;

                // 3️⃣ تغيير كلمة المرور
                var passwordHash = new PasswordHash(
                    _passwordHasher.Hash(request.NewPassword));

                user.ChangePassword(passwordHash);

                // 4️⃣ revoke كل الجلسات (security critical)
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

                // 5️⃣ commit
                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}