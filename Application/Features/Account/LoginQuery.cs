using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.Account
{
    public class LoginCommand : IRequest<IActionResult>
    {
        public required string UserName { get; set; }
        public required string Password { get; set; }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, IActionResult>
    {
        private readonly IAccountManager _accountManager;

        public LoginCommandHandler(IAccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async Task<IActionResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            return await _accountManager.Login(request);
        }
    }
}