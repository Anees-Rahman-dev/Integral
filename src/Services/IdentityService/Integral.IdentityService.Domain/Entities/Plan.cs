using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Domain.Entities
{
    public class Plan
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int MaxEmployees { get; set; }

        public int MaxUsers { get; set; }

        public decimal Price { get; set; }

        public ICollection<Tenant> Tenants { get; set; }
            = new List<Tenant>();
    }
}
