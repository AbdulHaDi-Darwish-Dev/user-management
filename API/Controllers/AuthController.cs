using MediatR;
using API.Attributes;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using BuildingBlocks.Shared.API;
using Application.UseCases.Auth;
using API.RateLimiting.Constants;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers;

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
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _mediator.Send(command);

        return result.ToActionResult();
    }

    [HttpPost("login/google")]
    [SlidingWindowRateLimit(3, "1m")]
    public async Task<IActionResult> LoginWithGoogle([FromBody] LoginWithGoogleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var command = new LoginWithGoogleCommand(dto.Token);

        var result = await _mediator.Send(command);

        return result.ToActionResult();
    }

    [HttpPost("refresh")]
    [SlidingWindowRateLimit(15, "1m")]
    [Authorize]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _mediator.Send(command);

        return result.ToActionResult();
    }

    [HttpPost("logout")]
    [EnableRateLimiting(RateLimitPolicies.PublicApi_60)]
    public async Task<IActionResult> Logout([FromBody] LogoutUserCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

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
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _mediator.Send(
            new VerifyEmailByOtpCommand(dto.Email, dto.Code));

        return result.ToActionResult();
    }

    [HttpPost("resend-verification/token")]
    [SlidingWindowRateLimit(5, "10m")]
    public async Task<IActionResult> ResendVerificationByToken([FromBody] ResendEmailDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _mediator.Send(
            new ResendEmailVerificationCommand(dto.Email, ResendType.Token));

        return result.ToActionResult();
    }

    [HttpPost("resend-verification/otp")]
    [SlidingWindowRateLimit(3, "10m")]
    public async Task<IActionResult> ResendVerificationByOtp([FromBody] ResendEmailDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _mediator.Send(
            new ResendEmailVerificationCommand(dto.Email, ResendType.Otp));

        return result.ToActionResult();
    }
}