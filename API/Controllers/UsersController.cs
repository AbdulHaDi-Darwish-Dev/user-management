using MediatR;
using API.Common;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Application.Authorization;
using Application.UseCases.Users;
using Microsoft.AspNetCore.Authorization;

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

        [HttpPost("CreateUser")]
        [Authorize(Policy = Permissions.Users_Create)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName) ||
                string.IsNullOrWhiteSpace(dto.Password) ||
                string.IsNullOrWhiteSpace(dto.RoleId))
                return BadRequest("Please Check your input Request");

            var command = new CreateUserCommand(dto.UserName, dto.Password, dto.RoleId);

            var result = await _mediator.Send(command);

            return result.ToActionResult();
        }

        [HttpGet("All")]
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
    }
}