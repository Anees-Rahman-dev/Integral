using Integral.IdentityService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Domain.Entities
{
    public class Tenant : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty; //A slug is a readable identifier that can later be used to identify an organization during login or routing.

        public bool IsActive { get; set; } = true;

        public ICollection<User> Users { get; set; } = new List<User>();

        public ICollection<Role> Roles { get; set; } = new List<Role>();

        public int PlanId { get; set; }

        public Plan Plan { get; set; } = null!;
    }
}
