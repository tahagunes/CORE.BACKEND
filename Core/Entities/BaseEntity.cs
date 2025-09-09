using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.core.Core.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}