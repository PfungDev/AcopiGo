using System;

namespace AcopiGo.Domain.Entities
{
    public class Field
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid FarmerId { get; set; }
        public Farmer? Farmer { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
    }
}
