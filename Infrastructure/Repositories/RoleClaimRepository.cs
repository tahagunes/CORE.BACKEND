using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service;
using backend.core.Infrastructure.Data;
using backend.core.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.core.Infrastructure.Repositories
{
    public class RoleClaimRepository : IRoleClaimRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public RoleClaimRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<CustomRoleClaim> AddRoleClaimAsync(CustomRoleClaim roleClaim)
        {
            await _dbContext.RoleClaims.AddAsync(roleClaim);
            await _dbContext.SaveChangesAsync();
            return roleClaim;
        }

        public async Task<CustomRoleClaim?> GetRoleClaimByIdAsync(Guid id)
        {
            var roleClaim = await _dbContext.RoleClaims
                .FirstOrDefaultAsync(rc => rc.Id == id);
            return roleClaim;
        }

        public async Task<List<CustomRoleClaim>> GetRoleClaimByRoleIdAsync(Guid roleId)
        {
            var roleClaims = await _dbContext.RoleClaims
                .Where(rc => rc.RoleId == roleId)
                .ToListAsync();
            return roleClaims;
        }

        public async Task<IActionResult> RemoveRoleClaimAsync(CustomRoleClaim roleClaim)
        {
            _dbContext.RoleClaims.Remove(roleClaim);
            await _dbContext.SaveChangesAsync();
            return new OkObjectResult($"Role claim with ID {roleClaim.Id} removed successfully");

        }

        public async Task<IActionResult> UpdateRoleClaimAsync(CustomRoleClaim roleClaim)
        {
            _dbContext.RoleClaims.Update(roleClaim);
            await _dbContext.SaveChangesAsync();
            return new OkObjectResult($"Role claim with ID {roleClaim.Id} updated successfully");
        }
    }
}