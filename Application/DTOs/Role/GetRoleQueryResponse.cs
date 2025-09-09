using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.core.Application.DTOs.Role
{
    public class GetRoleQueryResponse
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string Name { get; set; } = string.Empty;
        public string NormalizedName { get; set; } = string.Empty;
    }
}