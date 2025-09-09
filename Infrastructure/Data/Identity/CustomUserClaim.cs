using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace backend.core.Infrastructure.Data.Identity
{
    public class CustomUserClaim : IdentityUserClaim<Guid>
    {
        public new Guid Id { get; set; }
    }
}