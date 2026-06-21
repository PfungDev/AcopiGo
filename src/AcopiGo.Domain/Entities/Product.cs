using System;

namespace AcopiGo.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = "Kg";
        public decimal BasePricePerKg { get; set; }
    }
}
