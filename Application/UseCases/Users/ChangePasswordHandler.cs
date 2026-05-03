using Application.Common.Interfaces;
using Application.Repositories;
using Application.Services.Security;
using BuildingBlocks.Shared.Core;
using Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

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
                var currentUserId = ID.From(_currentUser.UserId);

                var userResult = await _unitOfWork.Users
                    .GetUserForChangePasswordAsync(u => u.Id == currentUserId);

                if (!userResult.Success || userResult.Result == null)
                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);

                var user = userResult.Result;

                // 🔐 1. تحقق من كلمة المرور الحالية
                var isValid = _passwordHasher.Verify(
                    request.CurrentPassword,
                    user.PasswordHash.Value);

                if (!isValid)
                    return OutputResult<bool>.Fail("Current password is incorrect", ErrorCodes.NotFound);

                // ⚠️ 2. منع إعادة نفس كلمة المرور
                var isSame = _passwordHasher.Verify(
                    request.NewPassword,
                    user.PasswordHash.Value);

                if (isSame)
                    return OutputResult<bool>.Fail("New password must be different", ErrorCodes.InvalidCredentials);

                // 🔒 3. تغيير كلمة المرور
                var newHash = new PasswordHash(
                    _passwordHasher.Hash(request.NewPassword));

                user.ChangePassword(newHash);

                // 🔥 4. إلغاء كل الجلسات
                var refreshTokensResult = await _unitOfWork.RefreshTokens
                    .GetActiveTokensAsync(r => r.UserId == user.Id && !r.IsRevoked);

                if (refreshTokensResult.Success && refreshTokensResult.Result != null)
                {
                    foreach (var token in refreshTokensResult.Result)
                    {
                        token.Revoke();
                    }
                }

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}