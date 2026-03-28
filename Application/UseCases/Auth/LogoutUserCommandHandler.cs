using Shared;
using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Services.Security;

namespace Application.UseCases.Auth
{
    public sealed class LogoutUserCommandHandler
        : BaseHandler<LogoutUserCommand, bool>,
          IRequestHandler<LogoutUserCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenHasher _hasher;

        public LogoutUserCommandHandler(IUnitOfWork unitOfWork, ITokenHasher hasher)
        {
            _unitOfWork = unitOfWork;
            _hasher = hasher;
        }

        public async Task<OutputResult<bool>> Handle(
            LogoutUserCommand request, 
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async c =>
            {
                var tokenHash = _hasher.Hash(c.RefreshToken);

                var storedTokenResult = await _unitOfWork.RefreshTokens
                    .GetByTokenAsync(new Token(tokenHash));

                if (!storedTokenResult.Success)
                    return OutputResult<bool>.Fail("Invalid refresh token", ErrorCodes.InvalidToken);

                var storedToken = storedTokenResult.Result;

                storedToken.Revoke();

                await _unitOfWork.RefreshTokens.RevokeAsync(storedToken);

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}