using MediatR;
using API.Common;
using API.Attributes;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Application.UseCases.Auth;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        [RateLimit(5, "1m")]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("refresh")]
        [Authorize]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenCommand command)
        {
            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutUserCommand command)
        {
            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet("verify-email/token")]
        public async Task<IActionResult> VerifyEmailByToken([FromQuery] string token)
        {
            var result = await _mediator.Send(
                new VerifyEmailByTokenCommand(token));

            return result.ToActionResult();
        }

        [HttpPost("verify-email/otp")]
        public async Task<IActionResult> VerifyEmailByOtp([FromBody] VerifyEmailOtpDto dto)
        {
            var result = await _mediator.Send(
                new VerifyEmailByOtpCommand(dto.Email, dto.Code));

            return result.ToActionResult();
        }

        [HttpPost("resend-verification/token")]
        public async Task<IActionResult> ResendVerificationByToken([FromBody] ResendEmailDto dto)
        {
            var result = await _mediator.Send(
                new ResendEmailVerificationCommand(dto.Email, ResendType.Token));

            return result.ToActionResult();
        }

        [HttpPost("resend-verification/otp")]
        public async Task<IActionResult> ResendVerificationByOtp([FromBody] ResendEmailDto dto)
        {
            var result = await _mediator.Send(
                new ResendEmailVerificationCommand(dto.Email, ResendType.Otp));

            return result.ToActionResult();
        }
    }
}