using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Features.RoleClaim;
using backend.core.Application.Features.UserClaim;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserClaimController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserClaimController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddUserClaim([FromBody] AddUserClaimCommand request)
        {
            return await _mediator.Send(request);
        }
        [HttpPost("remove")]
        [Authorize]
        public async Task<IActionResult> RemoveUserClaim([FromBody] RemoveUserClaimCommand request)
        {
            return await _mediator.Send(request);
        }
        [HttpPost("update")]
        [Authorize]
        public async Task<IActionResult> UpdateUserClaim([FromBody] UpdateUserClaimCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}