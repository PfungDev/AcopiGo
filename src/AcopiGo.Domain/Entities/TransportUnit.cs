using System;

namespace AcopiGo.Domain.Entities
{
    public class TransportUnit
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public string DriverLicense { get; set; } = string.Empty;
        public string BrandModel { get; set; } = string.Empty;
    }
}
