using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Features.RoleClaim;
using backend.core.Application.Features.UserClaim;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Entities;
using backend.core.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Service.Managers
{
    public class UserClaimManager : IUserClaimManager
    {
        private readonly IUserClaimRepository _userClaimRepository;
        private readonly UserManager<AppUser> _userManager;

        public UserClaimManager(UserManager<AppUser> userManager, IUserClaimRepository userClaimRepository)
        {
            _userManager = userManager;
            _userClaimRepository = userClaimRepository;
        }

        public async Task<IActionResult> AddUserClaimAsync(AddUserClaimCommand request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            if (user == null)
            {
                return new NotFoundObjectResult($"User with ID {request.UserId} not found");
            }

            var existingClaim = await _userClaimRepository.GetUserClaimByUserIdAsync(request.UserId);
            foreach (var claim in existingClaim)
            {
                if (claim.ClaimType == request.ClaimType && claim.ClaimValue == request.ClaimValue)
                {
                    return new BadRequestObjectResult($"User claim with type '{request.ClaimType}' and value '{request.ClaimValue}' already exists for user '{user.UserName}'");
                }
            }

            var result = await _userClaimRepository.AddUserClaimAsync(new CustomUserClaim
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                ClaimType = request.ClaimType,
                ClaimValue = request.ClaimValue
            });

            return new OkObjectResult(result);
        }

        public async Task<IActionResult> RemoveUserClaimAsync(RemoveUserClaimCommand request)
        {
            var userClaim = await _userClaimRepository.GetUserClaimByIdAsync(request.UserId);
            if (userClaim == null)
            {
                return new NotFoundObjectResult($"User claim with ID {request.UserId} not found");
            }

            var result = await _userClaimRepository.RemoveUserClaimAsync(userClaim);
            return result;
        }

        public async Task<IActionResult> UpdateUserClaimAsync(UpdateUserClaimCommand request)
        {
            var userClaim = await _userClaimRepository.GetUserClaimByIdAsync(request.Id);
            if (userClaim == null)
            {
                return new NotFoundObjectResult($"User claim with ID {request.UserId} not found");
            }
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            if (user == null)
            {
                return new NotFoundObjectResult($"User with ID {request.UserId} not found");
            }

            userClaim.UserId = request.UserId;
            userClaim.ClaimType = request.ClaimType;
            userClaim.ClaimValue = request.ClaimValue;

            var result = await _userClaimRepository.UpdateUserClaimAsync(userClaim);
            return result;
        }
    }
}