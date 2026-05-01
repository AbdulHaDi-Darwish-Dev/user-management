using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed class RequestPasswordResetHandler
        : BaseHandler<RequestPasswordResetCommand, bool>,
          IRequestHandler<RequestPasswordResetCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;

        public RequestPasswordResetHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService)
        {
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(
            RequestPasswordResetCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async _ =>
            {
                var email = new Email(request.Email);

                var user = await _unitOfWork.Users
                    .GetWithoutRolesAsync(u => u.Email == email);

                // 🔥 لا نكشف إذا المستخدم موجود
                if (!user.Success || user.Result == null)
                    return OutputResult<bool>.Ok(true);

                switch (request.TypeVerification)
                {
                    case TypeVerification.Otp:
                        await _otpService.GenerateAndSendEmailVerificationOtpAsync(user.Result);
                        break;

                    case TypeVerification.Token:
                        await _otpService.GenerateAndSendEmailVerificationUrlAsync(user.Result);
                        break;
                }

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}