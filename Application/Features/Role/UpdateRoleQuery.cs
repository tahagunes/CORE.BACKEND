using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.Account
{
    public class UpdateRoleCommand : IRequest<IActionResult>
    {
        public required string Name { get; set; }
        public required Guid Id { get; set; }
    }
    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, IActionResult>
    {
        private readonly IRoleManager _roleManager;

        public UpdateRoleCommandHandler(IRoleManager roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            return await _roleManager.UpdateAsync(request);
        }
    }
}