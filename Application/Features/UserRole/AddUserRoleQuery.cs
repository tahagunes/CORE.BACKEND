using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.UserRole
{
    public class AddUserRoleCommand : IRequest<IActionResult>
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
    }
    public class AddUserRoleCommandHandler : IRequestHandler<AddUserRoleCommand, IActionResult>
    {
        private readonly IUserRoleClaimManager _userRoleClaimManager;
        public AddUserRoleCommandHandler(IUserRoleClaimManager userRoleClaimManager)
        {
            _userRoleClaimManager = userRoleClaimManager;
        }
        public async Task<IActionResult> Handle(AddUserRoleCommand request, CancellationToken cancellationToken)
        {
            return await _userRoleClaimManager.AddUserRoleAsync(request);
        }
    }
}