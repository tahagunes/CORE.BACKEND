using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace backend.core.Core.Entities
{
    public class UserRole : IdentityUserRole<Guid>
    {
        public virtual AppUser? User { get; set; }
        public virtual IdentityRole<Guid>? Role { get; set; }
    }
}