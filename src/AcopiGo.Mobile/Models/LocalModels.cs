using System;
using System.Collections.Generic;

namespace AcopiGo.Mobile.Models
{
    public class LocalFarmer
    {
        public Guid Id { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class LocalField
    {
        public Guid Id { get; set; }
        public Guid FarmerId { get; set; }
        public string FarmerName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
    }

    public class LocalProduct
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = "Kg";
        public decimal BasePricePerKg { get; set; }
    }

    public class LocalTransportUnit
    {
        public Guid Id { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public string DriverLicense { get; set; } = string.Empty;
        public string BrandModel { get; set; } = string.Empty;
    }

    public class LocalAcopioTicket
    {
        public Guid Id { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string SupervisorId { get; set; } = string.Empty;
        
        public Guid FarmerId { get; set; }
        public string FarmerName { get; set; } = string.Empty;
        
        public Guid FieldId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = string.Empty;
        
        public Guid TransportUnitId { get; set; }
        public string PlateNumber { get; set; } = string.Empty;
        
        public DateTime Date { get; set; }
        public decimal TarePerBag { get; set; }
        public int TotalBags { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal TotalTare { get; set; }
        public decimal NetWeight { get; set; }
        
        public string SignatureBase64 { get; set; } = string.Empty;
        
        public bool IsSynced { get; set; }
        public string WhatsAppStatus { get; set; } = "Pending";
        public string SunatGreNumber { get; set; } = string.Empty;
        public string SunatStatus { get; set; } = "Pending";

        public List<LocalAcopioDetail> Details { get; set; } = new List<LocalAcopioDetail>();
    }

    public class LocalAcopioDetail
    {
        public Guid Id { get; set; }
        public Guid LocalAcopioTicketId { get; set; }
        public int BagNumber { get; set; }
        public decimal Weight { get; set; }
    }
}
