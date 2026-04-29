using API.Common;
using API.RateLimiting.Constants;
using Application.Authorization;
using Application.UseCases.Permission;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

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