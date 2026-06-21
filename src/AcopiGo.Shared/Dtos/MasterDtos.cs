using System;
using System.ComponentModel.DataAnnotations;

namespace AcopiGo.Shared.Dtos
{
    public class TenantDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Ruc { get; set; } = string.Empty;
        public string SubscriptionStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class FarmerDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }

        [Required(ErrorMessage = "El documento de identidad (DNI/RUC) es requerido.")]
        public string DocumentNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del agricultor es requerido.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es requerido.")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "El formato de correo no es válido.")]
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    public class FieldDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }

        [Required(ErrorMessage = "El agricultor propietario del campo es requerido.")]
        public Guid FarmerId { get; set; }
        public string FarmerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del campo es requerido.")]
        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;
    }

    public class ProductDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }

        [Required(ErrorMessage = "El nombre del producto es requerido.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "La unidad de medida es requerida.")]
        public string UnitOfMeasure { get; set; } = string.Empty;

        [Range(0.01, 10000.00, ErrorMessage = "El precio base debe ser mayor a 0.")]
        public decimal BasePricePerKg { get; set; }
    }

    public class TransportUnitDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }

        [Required(ErrorMessage = "La placa del vehículo es requerida.")]
        public string PlateNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del chofer es requerido.")]
        public string DriverName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La licencia del chofer es requerida.")]
        public string DriverLicense { get; set; } = string.Empty;

        public string BrandModel { get; set; } = string.Empty;
    }
}
