using System;

namespace AcopiGo.Domain.Entities
{
    public class Farmer
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
