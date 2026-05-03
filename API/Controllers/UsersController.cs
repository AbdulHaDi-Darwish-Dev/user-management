using MediatR;
using API.Attributes;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Application.Authorization;
using BuildingBlocks.Shared.API;
using API.RateLimiting.Constants;
using Application.UseCases.Users;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Serilog;

namespace API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        private readonly ILogger<UsersController> _logger;

        public UsersController(IMediator mediator, ILogger<UsersController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost]
        [EnableRateLimiting(RateLimitPolicies.Register_3)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName) ||
                string.IsNullOrWhiteSpace(dto.Password) ||
                string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Please Check your input Request");

            var command = new RegisterUserCommand(dto.UserName, dto.Password, dto.Email);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Users_Read_All)]
        [EnableRateLimiting(RateLimitPolicies.Default_150)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllUsersQuery());

            return result.ToActionResult();
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Users_Read_Own)]
        [EnableRateLimiting(RateLimitPolicies.Default_150)]
        public async Task<IActionResult> GetUser([FromRoute] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("The Id cannot be empty or null");

            var query = new GetUserQuery(id);

            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }

        [HttpPatch("me")]
        [Authorize(Policy = Permissions.Users_Update_Own)]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username))
                return BadRequest();

            var data = new UpdateProfileData
            {
                Username = dto.Username
            };

            var command = new UpdateProfileCommand(data);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("me/delete/request")]
        [Authorize(Policy = Permissions.Users_Delete_Own)]
        [SlidingWindowRateLimit(3, "10m")]
        public async Task<IActionResult> RequestDeleteOwnAccount()
        {
            var result = await _mediator.Send(new RequestDeleteOwnAccountCommand());

            return result.ToActionResult();
        }

        [HttpPost("me/delete/confirm")]
        [Authorize(Policy = Permissions.Users_Delete_Own)]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> ConfirmDeleteOwnAccount([FromBody] ConfirmDeleteOwnAccountDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Otp))
                return BadRequest();

            var command = new ConfirmDeleteOwnAccountCommand(dto.Otp);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpDelete("{userId}")]
        [Authorize(Policy = Permissions.Users_Delete)]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> DeleteUserByAdmin([FromRoute] string userId)
        {
            var command = new DeleteAccountByAdminCommand(userId);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("{userId}/roles")]
        [Authorize(Policy = Permissions.Users_AssignRole)]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> AssignRole([FromRoute] string userId, [FromBody] AssignRoleDto dto)
        {
            if (dto.RoleId == null)
                return BadRequest();

            var command = new AssignRoleToUserCommand(userId, dto.RoleId);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("{userId}/roles/bulk")]
        [Authorize(Policy = Permissions.Users_AssignRole)]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> AssignRoles([FromRoute] string userId, [FromBody] AssignRolesDto dto)
        {
            if (dto.RoleIds == null || dto.RoleIds.Count <= 0)
                return BadRequest();

            var command = new AssignRoleToUserCommand(userId, dto.RoleIds);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpDelete("{userId}/roles/{roleId}")]
        [Authorize(Policy = Permissions.Users_RemoveRole)]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> RemoveRole([FromRoute] string userId, [FromRoute] string roleId)
        {
            var command = new RemoveRoleFromUserCommand(userId, roleId);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpDelete("{userId}/roles")]
        [Authorize(Policy = Permissions.Users_RemoveRole)]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> RemoveRoles([FromRoute] string userId, [FromBody] RemoveRolesFromUserDto dto)
        {
            if (dto.RoleIds == null || dto.RoleIds.Count <= 0)
                return BadRequest();

            var command = new RemoveRoleFromUserCommand(userId, dto.RoleIds);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("password/reset/request")]
        [SlidingWindowRateLimit(3, "10m")]
        public async Task<IActionResult> RequestPasswordResetByOtp([FromBody] ForgotPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest();

            var command = new RequestPasswordResetCommand(dto.Email, TypeVerification.Otp);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("password/reset/request/token")]
        [SlidingWindowRateLimit(3, "10m")]
        public async Task<IActionResult> RequestPasswordResetByToken([FromBody] ForgotPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest();

            var command = new RequestPasswordResetCommand(dto.Email, TypeVerification.Token);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("password/reset/confirm")]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> ResetPasswordByOtp([FromBody] ResetPasswordOtpDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Otp) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest();

            var command = new ResetPasswordByOtpCommand(dto.Email, dto.Otp, dto.NewPassword);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("password/reset/confirm/token")]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> ResetPasswordByToken([FromBody] ResetPasswordTokenDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Token) ||
               string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest();

            var command = new ResetPasswordByTokenCommand(dto.Token, dto.NewPassword);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("me/password")]
        [Authorize]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest();

            var command = new ChangePasswordCommand(dto.CurrentPassword, dto.NewPassword);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("me/email/request")]
        [Authorize]
        [SlidingWindowRateLimit(3, "10m")]
        public async Task<IActionResult> RequestEmailChangeByOtp([FromBody] RequestEmailChangeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                string.IsNullOrWhiteSpace(dto.NewEmail))
                return BadRequest();

            var command = new RequestEmailChangeCommand(dto.CurrentPassword, dto.NewEmail, EmailChangeVerificationType.Otp);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("me/email/request/token")]
        [Authorize]
        [SlidingWindowRateLimit(3, "10m")]
        public async Task<IActionResult> RequestEmailChangeByToken([FromBody] RequestEmailChangeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                string.IsNullOrWhiteSpace(dto.NewEmail))
                return BadRequest();

            var command = new RequestEmailChangeCommand(dto.CurrentPassword, dto.NewEmail, EmailChangeVerificationType.Token);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("me/email/confirm")]
        [Authorize]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> ConfirmEmailChangeByOtp([FromBody] ConfirmEmailChangeOtpDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Otp))
                return BadRequest();

            var command = new ConfirmEmailChangeCommand(
                EmailChangeVerificationType.Otp,
                dto.Otp);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet("me/email/confirm")]
        [Authorize]
        [EnableRateLimiting(RateLimitPolicies.General_40)]
        public async Task<IActionResult> ConfirmEmailChangeByToken([FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return BadRequest();

            var command = new ConfirmEmailChangeCommand(
                EmailChangeVerificationType.Token,
                token);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }
    }
}