using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.DTOs.Account;
using backend.core.Application.Features.UserRole;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Common;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Service.Managers
{
    public class UserRoleClaimManager : IUserRoleClaimManager
    {
        private readonly IUserRoleClaimRepository _userRoleClaimRepository;
        public UserRoleClaimManager(IUserRoleClaimRepository userRoleClaimRepository)
        {
            _userRoleClaimRepository = userRoleClaimRepository;
        }
        public async Task<IActionResult> AddUserRoleAsync(AddUserRoleCommand request)
        {
            var roles = await _userRoleClaimRepository.GetRolesByUserId(request.UserId);
            if (roles != null && roles.Any(r => r.RoleId == request.RoleId))
            {
                return new BadRequestObjectResult("User already has this role.");
            }
            var result = await _userRoleClaimRepository.AddUserRole(request.UserId, request.RoleId);
            if (result)
            {
                return new OkObjectResult("User role added successfully.");
            }
            else
            {
                return new BadRequestObjectResult("Failed to add user role.");
            }
        }

        public async Task<PaginatedResult<GetUserRoleClaimQueryResponse>> GetAsync(GetUserRoleCommand request)
        {
            var userRoles = await _userRoleClaimRepository.GetUserRoles(request);
            var totalCount = userRoles.Count();
            var paginatedUserRoles = userRoles
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();
            var userRolesDtos = userRoles.Select(ur => new GetUserRoleClaimQueryResponse
            {
                UserId = ur.UserId,
                RoleId = ur.RoleId,
                UserName = ur.User?.UserName ?? string.Empty,
                RoleName = ur.Role?.Name ?? string.Empty
            }).ToList();
            return new PaginatedResult<GetUserRoleClaimQueryResponse>(
                userRolesDtos,
                totalCount,
                request.PageNumber,
                request.PageSize
            );
        }

        public async Task<IActionResult> RemoveUserRoleAsync(RemoveUserRoleCommand request)
        {
            var roles = await _userRoleClaimRepository.GetRolesByUserId(request.UserId);
            if (roles != null && !roles.Any(r => r.RoleId == request.RoleId))
            {
                return new BadRequestObjectResult("User does not have this role.");
            }
            var result = await _userRoleClaimRepository.RemoveUserRole(request.UserId, request.RoleId);
            if (result)
            {
                return new OkObjectResult("User role removed successfully.");
            }
            else
            {
                return new BadRequestObjectResult("Failed to remove user role.");
            }
        }
    }
}