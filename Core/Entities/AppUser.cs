using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Core.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace backend.core.Core.Entities
{
    public class AppUser : IdentityUser<Guid>, IAuditable
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    }
}