using MediatR;
using Application.Repositories;
using Microsoft.AspNetCore.Mvc;
using Application.Authorization;
using BuildingBlocks.Shared.API;
using API.RateLimiting.Constants;
using Application.UseCases.Permission;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Domain.Entities;
using Domain.ValueObjects;

namespace API.Controllers
{

    [ApiController]
    [Route("api/permissions")]
    public class PermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public PermissionsController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        [HttpGet("All")]
        [Authorize(Policy = Permissions.Permissions_Read_All)]
        [EnableRateLimiting(RateLimitPolicies.Default_150)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetPermissionsQuery());

            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] string permissionName)
        {
            var permission = Permission.Create(ID.New(), new PermissionName(permissionName));

            var result = await _unitOfWork.Permissions.AddPermissionAsync(permission);

            await _unitOfWork.CommitAsync();

            return Ok();
        }
    }
}