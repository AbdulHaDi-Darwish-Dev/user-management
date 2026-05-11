using MediatR;
using API.Attributes;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using BuildingBlocks.Shared.API;
using Application.UseCases.Auth;
using API.RateLimiting.Constants;
using Microsoft.AspNetCore.RateLimiting;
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
        [SlidingWindowRateLimit(3, "1m")]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Identifier) || string.IsNullOrWhiteSpace(command.Password))
                return BadRequest("Identifier or password are required.");

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("login/google")]
        [SlidingWindowRateLimit(3, "1m")]
        public async Task<IActionResult> LoginWithGoogle([FromBody] LoginWithGoogleCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Token) || command.Token == null)
                return BadRequest("Google token is required.");

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("refresh")]
        [SlidingWindowRateLimit(15, "1m")]
        [Authorize]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.RefreshToken) || command.RefreshToken == null)
                return BadRequest("Refresh token is required.");

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("logout")]
        [EnableRateLimiting(RateLimitPolicies.PublicApi_60)]
        public async Task<IActionResult> Logout([FromBody] LogoutUserCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.RefreshToken) || command.RefreshToken == null)
                return BadRequest("Refresh token is required.");

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet("verify-email/token")]
        [SlidingWindowRateLimit(5, "10m")]
        public async Task<IActionResult> VerifyEmailByToken([FromQuery] string token)
        {
            var result = await _mediator.Send(
                new VerifyEmailByTokenCommand(token));

            return result.ToActionResult();
        }

        [HttpPost("verify-email/otp")]
        [SlidingWindowRateLimit(3, "10m")]
        public async Task<IActionResult> VerifyEmailByOtp([FromBody] VerifyEmailOtpDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Code))
                return BadRequest("Email or code are required.");

            var result = await _mediator.Send(
                new VerifyEmailByOtpCommand(dto.Email, dto.Code));

            return result.ToActionResult();
        }

        [HttpPost("resend-verification/token")]
        [SlidingWindowRateLimit(5, "10m")]
        public async Task<IActionResult> ResendVerificationByToken([FromBody] ResendEmailDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required.");

            var result = await _mediator.Send(
                new ResendEmailVerificationCommand(dto.Email, ResendType.Token));

            return result.ToActionResult();
        }

        [HttpPost("resend-verification/otp")]
        [SlidingWindowRateLimit(3, "10m")]
        public async Task<IActionResult> ResendVerificationByOtp([FromBody] ResendEmailDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required.");

            var result = await _mediator.Send(
                new ResendEmailVerificationCommand(dto.Email, ResendType.Otp));

            return result.ToActionResult();
        }
    }
}