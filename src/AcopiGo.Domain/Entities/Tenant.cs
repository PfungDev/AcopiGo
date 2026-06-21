using System;

namespace AcopiGo.Domain.Entities
{
    public class Tenant
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Ruc { get; set; } = string.Empty;
        public string SubscriptionStatus { get; set; } = "Active"; // Active, Suspended
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
