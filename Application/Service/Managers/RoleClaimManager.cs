using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using backend.core.Application.Features.RoleClaim;
using backend.core.Application.Service.Interfaces;
using backend.core.Infrastructure.Data;
using backend.core.Infrastructure.Data.Identity;
using backend.core.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Service.Managers
{
    public class RoleClaimManager : IRoleClaimManager
    {
        private readonly RoleManager<IdentityRole<Guid>> _identityRoleManager;
        private readonly IRoleClaimRepository _roleClaimRepository;
        public RoleClaimManager(RoleManager<IdentityRole<Guid>> identityRoleManager, IRoleClaimRepository roleClaimRepository)
        {
            _roleClaimRepository = roleClaimRepository;
            _identityRoleManager = identityRoleManager;
        }
        public async Task<IActionResult> AddRoleClaimAsync(AddRoleClaimCommand request)
        {
            var role = _identityRoleManager.FindByIdAsync(request.RoleId.ToString()).Result;
            if (role == null)
            {
                return new NotFoundObjectResult($"Role with ID {request.RoleId} not found");
            }

            var existingClaim = await _roleClaimRepository.GetRoleClaimByRoleIdAsync(request.RoleId);
            foreach (var claim in existingClaim)
            {
                if (claim.ClaimType == request.ClaimType && claim.ClaimValue == request.ClaimValue)
                {
                    return new BadRequestObjectResult($"Role claim with type '{request.ClaimType}' and value '{request.ClaimValue}' already exists for role '{role.Name}'");
                }
            }

            var result = await _roleClaimRepository.AddRoleClaimAsync(new CustomRoleClaim
            {
                Id = Guid.NewGuid(),
                RoleId = request.RoleId,
                ClaimType = request.ClaimType,
                ClaimValue = request.ClaimValue
            });

            return new OkObjectResult(result);
        }

        public async Task<IActionResult> RemoveRoleClaimAsync(RemoveRoleClaimCommand request)
        {

            var roleClaim = await _roleClaimRepository.GetRoleClaimByIdAsync(request.RoleId);
            if (roleClaim == null)
            {
                return new NotFoundObjectResult($"Role claim with ID {request.RoleId} not found");
            }
            var result = await _roleClaimRepository.RemoveRoleClaimAsync(roleClaim);
            return result;
        }

        public async Task<IActionResult> UpdateRoleClaimAsync(UpdateRoleClaimCommand request)
        {
            var roleClaim = await _roleClaimRepository.GetRoleClaimByIdAsync(request.Id);
            if (roleClaim == null)
            {
                return new NotFoundObjectResult($"Role claim with ID {request.Id} not found");
            }
            var role = await _identityRoleManager.FindByIdAsync(request.RoleId.ToString());
            if (role == null)
            {
                return new NotFoundObjectResult($"Role with ID {request.RoleId} not found");
            }

            roleClaim.RoleId = request.RoleId;
            roleClaim.ClaimType = request.ClaimType;
            roleClaim.ClaimValue = request.ClaimValue;

            var result = await _roleClaimRepository.UpdateRoleClaimAsync(roleClaim);
            return result;
        }
    }
}