using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Authorization;
using BuildingBlocks.Shared.API;
using API.RateLimiting.Constants;
using Application.UseCases.Permission;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers
{

    [ApiController]
    [Route("api/permissions")]
    public class PermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PermissionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("All")]
        [Authorize(Policy = Permissions.Permissions_Read_All)]
        [EnableRateLimiting(RateLimitPolicies.Default_150)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetPermissionsQuery());

            return result.ToActionResult();
        }
    }
}