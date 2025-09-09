using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Features.UserRole;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Entities;
using backend.core.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.core.Infrastructure.Repositories
{
    public class UserRoleClaimRepository : IUserRoleClaimRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public UserRoleClaimRepository(
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<bool> AddUserRole(Guid userId, Guid roleId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            var role = await _roleManager.FindByIdAsync(roleId.ToString());

            if (user == null || role == null || role.Name == null)
                return false;

            // Use the native UserManager to add a role to the user
            var result = await _userManager.AddToRoleAsync(user, role.Name);
            return result.Succeeded;
        }

        public async Task<bool> RemoveUserRole(Guid userId, Guid roleId)
        {
            var userRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (userRole == null)
                return false;

            var user = await _userManager.FindByIdAsync(userId.ToString());
            var role = await _roleManager.FindByIdAsync(roleId.ToString());

            if (user == null || role == null || role.Name == null)
                return false;

            // Use the native UserManager to remove a role from the user
            var result = await _userManager.RemoveFromRoleAsync(user, role.Name);
            return result.Succeeded;
        }

        public Task<List<UserRole>> GetRolesByUserId(Guid userId)
        {
            var roles = _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .ToList();
            return Task.FromResult(roles);
        }

        public Task<List<UserRole>> GetUserRoles(GetUserRoleCommand request)
        {
            var query = _context.UserRoles.Include(x => x.User).Include(y => y.Role).AsQueryable();

            if (request.UserId.HasValue)
            {
                query = query.Where(ur => ur.UserId == request.UserId.Value);
            }

            if (request.RoleId.HasValue)
            {
                query = query.Where(ur => ur.RoleId == request.RoleId.Value);
            }

            if (!string.IsNullOrEmpty(request.UserName))
            {
                query = query.Where(ur => ur.User != null && ur.User.UserName != null && ur.User.UserName.Contains(request.UserName));
            }

            if (!string.IsNullOrEmpty(request.RoleName))
            {
                query = query.Where(ur => ur.Role != null && ur.Role.Name != null && ur.Role.Name.Contains(request.RoleName));
            }

            var roles = query.ToList();
            return Task.FromResult(roles);
        }
    }
}