using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    public sealed class VerifyEmailByOtpHandler
        : BaseHandler<VerifyEmailByOtpCommand, bool>,
          IRequestHandler<VerifyEmailByOtpCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ISecurityCodeService _otpService;

        public VerifyEmailByOtpHandler(IUnitOfWork unitOfWork, ISecurityCodeService otpService)
        {
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(VerifyEmailByOtpCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async _ =>
            {
                var isValid = await _otpService.VerifyOtpAsync(request.Email, request.Code);

                if (!isValid)
                    return OutputResult<bool>.Fail("Invalid or expired code", ErrorCodes.VerificationFailed);

                var email = new Email(request.Email);

                var user = await _unitOfWork.Users.GetTrackingWithoutRolesAsync(u => u.Email == email);

                if (!user.Success || user.Result == null)
                    return OutputResult<bool>.Fail("Email not Found", ErrorCodes.NotFound);

                user.Result.VerifyEmail();

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}