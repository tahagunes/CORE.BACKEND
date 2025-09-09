using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Features.RoleClaim;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleClaimController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RoleClaimController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddRoleClaim([FromBody] AddRoleClaimCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("remove")]
        [Authorize]
        public async Task<IActionResult> RemoveRoleClaim([FromBody] RemoveRoleClaimCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("update")]
        [Authorize]
        public async Task<IActionResult> UpdateRoleClaim([FromBody] UpdateRoleClaimCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}