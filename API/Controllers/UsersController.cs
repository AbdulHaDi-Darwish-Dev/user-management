using API.Common;
using API.Extensions;
using Application.Authorization;
using Application.DTOs;
using Application.UseCases.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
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
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllUsersQuery());

            return result.ToActionResult();
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Users_Read_Own)]
        public async Task<IActionResult> GetUser([FromRoute] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("The Id cannot be empty or null");

            var query = new GetUserQuery(id);

            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }

        [HttpPost("{userId}/assign-role")]
        [Authorize(Policy = Permissions.Users_AssignRole)]
        public async Task<IActionResult> AssignRole([FromRoute] string userId, [FromBody] AssignRoleDto dto)
        {
            if (dto.RoleId == null)
                return BadRequest();

            var command = new AssignRoleToUserCommand(userId, dto.RoleId);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("{userId}/assign-roles")]
        [Authorize(Policy = Permissions.Users_AssignRole)]
        public async Task<IActionResult> AssignRoles([FromRoute] string userId, [FromBody] AssignRolesDto dto)
        {
            if (dto.RoleIds == null || dto.RoleIds.Count <= 0)
                return BadRequest();

            var command = new AssignRoleToUserCommand(userId, dto.RoleIds);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpDelete("{userId}/remove-role")]
        [Authorize(Policy = Permissions.Users_RemoveRole)]
        public async Task<IActionResult> RemoveRole([FromRoute] string userId, [FromBody] RemoveRoleFromUserDto dto)
        {
            if (dto.RoleId == null)
                return BadRequest();

            var command = new RemoveRoleFromUserCommand(userId, dto.RoleId);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpDelete("{userId}/remove-roles")]
        [Authorize(Policy = Permissions.Users_RemoveRole)]
        public async Task<IActionResult> RemoveRoles([FromRoute] string userId, [FromBody] RemoveRolesFromUserDto dto)
        {
            if (dto.RoleIds == null || dto.RoleIds.Count <= 0)
                return BadRequest();

            var command = new RemoveRoleFromUserCommand(userId, dto.RoleIds);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("forgot-password/otp")]
        public async Task<IActionResult> RequestPasswordResetByOtp([FromBody] ForgotPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest();

            var command = new RequestPasswordResetByOtpCommand(dto.Email);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("forgot-password/token")]
        public async Task<IActionResult> RequestPasswordResetByToken([FromBody] ForgotPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest();

            var command = new RequestPasswordResetByTokenCommand(dto.Email);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("reset-password/otp")]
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

        [HttpPost("reset-password/token")]
        public async Task<IActionResult> ResetByToken([FromBody] ResetPasswordTokenDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Token) ||
               string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest();

            var command = new ResetPasswordByTokenCommand(dto.Token, dto.NewPassword);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest();

            var command = new ChangePasswordCommand(dto.CurrentPassword, dto.NewPassword);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }
    }
}