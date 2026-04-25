using Shared;
using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;

namespace Application.UseCases.Users
{
    public sealed class RequestPasswordResetByTokenHandler
        : BaseHandler<RequestPasswordResetByTokenCommand, bool>,
          IRequestHandler<RequestPasswordResetByTokenCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;

        public RequestPasswordResetByTokenHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService)
        {
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(
            RequestPasswordResetByTokenCommand request,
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

                // 🔐 إرسال OTP
                await _otpService.GenerateAndSendEmailVerificationUrlAsync(user.Result);

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}