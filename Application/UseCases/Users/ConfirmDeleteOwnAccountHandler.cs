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
                var userId = ID.From(_currentUser.UserId);

                var userResult = await _unitOfWork.Users.GetTrackingWithoutRolesAsync(u => u.Id == userId);

                if (!userResult.Success || userResult.Result is null)
                    return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);

                var user = userResult.Result;

                if (user.IsDeleted)
                    return OutputResult<bool>.Ok(true); // Account already deleted, consider it a success

                var isValid = await _securityCodeService.VerifyDeleteAccountOtpAsync(user.Email.Value, request.Otp);

                if (!isValid)
                    return OutputResult<bool>.Fail("Invalid OTP", ErrorCodes.VerificationFailed);

                user.Delete();

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}