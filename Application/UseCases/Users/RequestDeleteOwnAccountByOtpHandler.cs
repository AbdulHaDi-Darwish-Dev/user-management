using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class RequestDeleteOwnAccountByOtpHandler
    : BaseHandler<RequestDeleteOwnAccountCommand, bool>,
        IRequestHandler<RequestDeleteOwnAccountCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUser _currentUser;

        private readonly ISecurityCodeService _securityCodeService;

        private readonly ILogger<RequestDeleteOwnAccountByOtpHandler> _logger;

        public RequestDeleteOwnAccountByOtpHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ISecurityCodeService securityCodeService,
            ILogger<RequestDeleteOwnAccountByOtpHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _securityCodeService = securityCodeService;
        }

        public async Task<OutputResult<bool>> Handle(
            RequestDeleteOwnAccountCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(RequestDeleteOwnAccountByOtpHandler), async _ =>
            {
                var currentUserId = ID.From(_currentUser.UserId);

                var userResult = await _unitOfWork.Users.GetWithoutRolesAsync(u => u.Id == currentUserId);

                if (!userResult.Success || userResult.Result is null)
                {
                    _logger.LogWarning("User not found for account deletion request: {UserId}", currentUserId.Value);
                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                }

                var user = userResult.Result;

                if (user.IsDeleted)
                {
                    _logger.LogInformation("Account deletion requested for already deleted account: {UserId}", currentUserId.Value);
                    return OutputResult<bool>.Fail("Account already deleted", ErrorCodes.InactiveResource);
                }

                try
                {
                    await _securityCodeService.GenerateAndSendDeleteAccountOtpAsync(user);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending account deletion OTP: {UserId}", currentUserId.Value);
                }

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}