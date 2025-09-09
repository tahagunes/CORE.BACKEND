using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.UserClaim
{
    public class UpdateUserClaimCommand : IRequest<IActionResult>
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public required string ClaimType { get; set; }
        public required string ClaimValue { get; set; }
    }
    public class UpdateUserClaimCommandHandler : IRequestHandler<UpdateUserClaimCommand, IActionResult>
    {
        private readonly IUserClaimManager _userClaimManager;
        public UpdateUserClaimCommandHandler(IUserClaimManager userClaimManager)
        {
            _userClaimManager = userClaimManager;
        }
        public async Task<IActionResult> Handle(UpdateUserClaimCommand request, CancellationToken cancellationToken)
        {
            return await _userClaimManager.UpdateUserClaimAsync(request);
        }
    }
}