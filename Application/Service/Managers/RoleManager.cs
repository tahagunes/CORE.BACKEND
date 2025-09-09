using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.DTOs.Role;
using backend.core.Application.Features.Account;
using backend.core.Application.Features.Role;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.core.Application.Service.Managers
{
    public class RoleManager : IRoleManager
    {
        private readonly RoleManager<IdentityRole<Guid>> _identityRoleManager;

        public RoleManager(RoleManager<IdentityRole<Guid>> identityRoleManager)
        {
            _identityRoleManager = identityRoleManager;
        }

        public async Task<IActionResult> CreateAsync(CreateRoleCommand request)
        {

            var role = new IdentityRole<Guid>
            {
                Name = request.Name,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };

            var result = await _identityRoleManager.CreateAsync(role);

            if (result.Succeeded)
            {
                return new OkObjectResult(role);
            }

            return new BadRequestObjectResult(result.Errors.Select(e => e.Description));
        }

        public Task<IActionResult> DeleteAsync(DeleteRoleCommand request)
        {
            var role = _identityRoleManager.Roles.FirstOrDefault(r => r.Id == request.Id);

            if (role == null)
            {
                return Task.FromResult<IActionResult>(new NotFoundObjectResult("Role not found"));
            }

            var result = _identityRoleManager.DeleteAsync(role).Result;

            if (result.Succeeded)
            {
                return Task.FromResult<IActionResult>(new OkObjectResult(role));
            }

            return Task.FromResult<IActionResult>(new BadRequestObjectResult(result.Errors.Select(e => e.Description)));
        }

        public async Task<PaginatedResult<GetRoleQueryResponse>> GetAsync(GetRoleCommand request)
        {
            var roles = _identityRoleManager.Roles.AsQueryable();

            if (request.Id.HasValue)
            {
                roles = roles.Where(r => r.Id == request.Id.Value);
            }

            if (!string.IsNullOrEmpty(request.Name))
            {
                roles = roles.Where(r => r.Name != null && r.Name.Contains(request.Name));
            }

            if (!string.IsNullOrEmpty(request.NormalizedName))
            {
                roles = roles.Where(r => r.NormalizedName != null && r.NormalizedName.Contains(request.NormalizedName));
            }


            if (request.IsDecsending)
            {
                roles = roles.OrderByDescending(x => x.Name);
            }
            else
            {
                roles = roles.OrderBy(x => x.Name);
            }

            var totalCount = await roles.CountAsync();
            var rolesList = await roles
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();
            var roleDtos = rolesList.Select(role => new GetRoleQueryResponse
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                NormalizedName = role.NormalizedName ?? string.Empty,
            }).ToList();
            return new PaginatedResult<GetRoleQueryResponse>(
                roleDtos,
                totalCount,
                request.PageNumber,
                request.PageSize
            );
        }

        public Task<IActionResult> UpdateAsync(UpdateRoleCommand request)
        {
            var role = _identityRoleManager.Roles.FirstOrDefault(r => r.Id == request.Id);

            if (role == null)
            {
                return Task.FromResult<IActionResult>(new NotFoundObjectResult("Role not found"));
            }

            role.Name = request.Name;

            var result = _identityRoleManager.UpdateAsync(role).Result;

            if (result.Succeeded)
            {
            }
            return Task.FromResult<IActionResult>(new OkObjectResult(role));

        }
    }
}