using backend.core.Application.DTOs.Account;
using backend.core.Application.Features;
using backend.core.Application.Features.Account;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Common;
using backend.core.Core.Entities;
using backend.core.Core.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static backend.core.Application.Features.Account.GetRefreshTokenQuery;

namespace backend.core.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] CreateUserCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpGet("get-user")]
        [Authorize]
        public async Task<IActionResult> GetUserAll([FromQuery] GetUserCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromQuery] RefreshTokenCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("update-user")]
        [Authorize]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpDelete("delete-user")]
        [Authorize]
        public async Task<IActionResult> DeleteUser(DeleteUserCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
