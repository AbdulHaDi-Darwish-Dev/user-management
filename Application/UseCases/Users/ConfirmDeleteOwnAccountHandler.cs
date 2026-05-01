using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Common.Interfaces;

namespace Application.UseCases.Users
{
    public sealed class ConfirmDeleteOwnAccountHandler
        : BaseHandler<ConfirmDeleteOwnAccountCommand, bool>,
          IRequestHandler<ConfirmDeleteOwnAccountCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ICurrentUser _currentUser;

        private readonly ISecurityCodeService _securityCodeService;

        public ConfirmDeleteOwnAccountHandler(
            IUnitOfWork unitOfWork,
            ICurrentUser currentUser,
            ISecurityCodeService securityCodeService)
        {
            _unitOfWork = unitOfWork;

            _currentUser = currentUser;

            _securityCodeService = securityCodeService;
        }

        public async Task<OutputResult<bool>> Handle(ConfirmDeleteOwnAccountCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async _ =>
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