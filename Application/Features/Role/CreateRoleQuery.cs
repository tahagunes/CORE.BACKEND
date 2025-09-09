using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using backend.core.Application.Service.Managers;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.Account
{
    public class CreateRoleCommand : IRequest<IActionResult>
    {
        public required string Name { get; set; }
    }

    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, IActionResult>
    {
        private readonly IRoleManager _roleManager;

        public CreateRoleCommandHandler(IRoleManager roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            return await _roleManager.CreateAsync(request);
        }
    }

}