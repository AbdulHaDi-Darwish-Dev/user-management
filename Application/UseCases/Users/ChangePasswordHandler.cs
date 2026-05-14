using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.Interfaces;
using Application.Services.Security;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public class ChangePasswordHandler
     : BaseHandler<ChangePasswordCommand, bool>,
       IRequestHandler<ChangePasswordCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IPasswordHasher _passwordHasher;

        private readonly ILogger<ChangePasswordHandler> _logger;

        public ChangePasswordHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            IPasswordHasher passwordHasher,
            ILogger<ChangePasswordHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _passwordHasher = passwordHasher;
        }

        public async Task<OutputResult<bool>> Handle(
            ChangePasswordCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(ChangePasswordHandler), async _ =>
            {
                try
                {
                    var currentUserId = ID.From(_currentUser.UserId);
                    _logger.LogInformation("Password change attempt started for user: {UserId}", currentUserId.Value);

                    var userResult = await _unitOfWork.Users
                        .GetUserForChangePasswordAsync(u => u.Id == currentUserId);

                    if (!userResult.Success || userResult.Result == null)
                    {
                        _logger.LogWarning("User not found for password change: {UserId}", currentUserId.Value);
                        return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                    }

                    var user = userResult.Result;
                    _logger.LogDebug("User retrieved successfully for password change: {UserId}", currentUserId.Value);

                    // 🔐 1. تحقق من كلمة المرور الحالية
                    var isValid = _passwordHasher.Verify(
                        request.CurrentPassword,
                        user.PasswordHash.Value);

                    if (!isValid)
                    {
                        _logger.LogWarning("Current password verification failed for user: {UserId}", currentUserId.Value);
                        return OutputResult<bool>.Fail("Current password is incorrect", ErrorCodes.NotFound);
                    }

                    _logger.LogDebug("Current password verified successfully for user: {UserId}", currentUserId.Value);

                    // ⚠️ 2. منع إعادة نفس كلمة المرور
                    var isSame = _passwordHasher.Verify(
                        request.NewPassword,
                        user.PasswordHash.Value);

                    if (isSame)
                    {
                        _logger.LogWarning("Password change attempted with same password for user: {UserId}", currentUserId.Value);
                        return OutputResult<bool>.Fail("New password must be different", ErrorCodes.InvalidCredentials);
                    }

                    _logger.LogDebug("New password is different from current password for user: {UserId}", currentUserId.Value);

                    // 🔒 3. تغيير كلمة المرور
                    var newHash = new PasswordHash(
                        _passwordHasher.Hash(request.NewPassword));

                    user.ChangePassword(newHash);
                    _logger.LogDebug("Password hash updated for user: {UserId}", currentUserId.Value);

                    // 🔥 4. إلغاء كل الجلسات
                    var refreshTokensResult = await _unitOfWork.RefreshTokens
                        .GetActiveTokensAsync(r => r.UserId == user.Id && !r.IsRevoked);

                    if (refreshTokensResult.Success && refreshTokensResult.Result != null)
                    {
                        var activeTokenCount = refreshTokensResult.Result.Count();
                        foreach (var token in refreshTokensResult.Result)
                        {
                            token.Revoke();
                        }
                        _logger.LogInformation("{TokenCount} active sessions revoked after password change for user: {UserId}", 
                            activeTokenCount, currentUserId.Value);
                    }
                    else
                    {
                        _logger.LogDebug("No active sessions found to revoke for user: {UserId}", currentUserId.Value);
                    }

                    await _unitOfWork.CommitAsync();
                    _logger.LogInformation("Database changes committed for password change - user: {UserId}", currentUserId.Value);

                    _logger.LogInformation("Password successfully changed and all sessions revoked for user: {UserId}", currentUserId.Value);
                    return OutputResult<bool>.Ok(true);
                }
                catch (Exception ex)
                {
                    var currentUserId = ID.From(_currentUser.UserId);
                    _logger.LogError(ex, "An error occurred during password change for user: {UserId}", currentUserId.Value);
                    throw;
                }
            });
        }
    }
}