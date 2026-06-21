using Microsoft.AspNetCore.Identity;
using System;

namespace AcopiGo.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public Guid? TenantId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // SuperAdmin, TenantAdmin, Supervisor
    }
}
