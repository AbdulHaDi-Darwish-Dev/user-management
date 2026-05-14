using MediatR;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Application.Authorization;
using BuildingBlocks.Shared.API;
using API.RateLimiting.Constants;
using Application.UseCases.Roles;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers;

[ApiController]
[Route("api/roles")]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("All")]
    [Authorize(Policy = Permissions.Roles_Read_All)]
    [EnableRateLimiting(RateLimitPolicies.Default_150)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetPermissionsQuery());

        return result.ToActionResult();
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Roles_Create)]
    [EnableRateLimiting(RateLimitPolicies.General_40)]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var command = new CreateRoleCommand(dto.Name, dto.Level);
        var result = await _mediator.Send(command);

        return result.ToActionResult();
    }

    [HttpPost("{roleId}/permission")]
    [Authorize(Policy = Permissions.Roles_AssignPermission)]
    [EnableRateLimiting(RateLimitPolicies.General_40)]
    public async Task<IActionResult> AssignPermission([FromRoute] string roleId, [FromBody] AssignPermissionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var command = new AssignPermissionsToRoleCommand(roleId, dto.PermissionId);

        var result = await _mediator.Send(command);

        return result.ToActionResult();
    }

    [HttpPost("{roleId}/permissions")]
    [Authorize(Policy = Permissions.Roles_AssignPermission)]
    [EnableRateLimiting(RateLimitPolicies.General_40)]
    public async Task<IActionResult> AssignPermissions([FromRoute] string roleId, [FromBody] AssignPermissionsDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var command = new AssignPermissionsToRoleCommand(roleId, dto.PermissionIds);

        var result = await _mediator.Send(command);

        return result.ToActionResult();
    }

    [HttpDelete("{roleId}/permission")]
    [Authorize(Policy = Permissions.Roles_RemovePermission)]
    [EnableRateLimiting(RateLimitPolicies.General_40)]
    public async Task<IActionResult> RemovePermission([FromRoute] string roleId, [FromBody] RemovePermissionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var command = new RemovePermissionsFromRoleCommand(roleId, dto.PermissionId);

        var result = await _mediator.Send(command);

        return result.ToActionResult();
    }

    [HttpDelete("{roleId}/permissions")]
    [Authorize(Policy = Permissions.Roles_RemovePermission)]
    [EnableRateLimiting(RateLimitPolicies.General_40)]
    public async Task<IActionResult> RemovePermissions([FromRoute] string roleId, [FromBody] RemovePermissionsDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var command = new RemovePermissionsFromRoleCommand(roleId, dto.PermissionIds);

        var result = await _mediator.Send(command);

        return result.ToActionResult();
    }
}