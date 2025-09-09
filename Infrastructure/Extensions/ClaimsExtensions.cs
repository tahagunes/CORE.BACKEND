using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace backend.core.Infrastructure.Extensions
{
    public static class ClaimsExtensions
    {
        private static string? _givenNameClaimUrl;

        public static void Initialize(IConfiguration configuration)
        {
            _givenNameClaimUrl = configuration["Jwt:GivenNameClaimUrl"];
        }
        public static string GetUserName(this ClaimsPrincipal user)
        {
            return user.Claims.SingleOrDefault(x => x.Type.Equals(_givenNameClaimUrl))?.Value ?? string.Empty;
        }

        public static string GetUserId(this ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }
    }
}