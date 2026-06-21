using System;
using System.Collections.Generic;

namespace AcopiGo.Shared.Dtos
{
    public class AcopioTicketDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string SupervisorId { get; set; } = string.Empty;
        public string SupervisorName { get; set; } = string.Empty;
        
        public Guid FarmerId { get; set; }
        public string FarmerName { get; set; } = string.Empty;
        public string FarmerPhone { get; set; } = string.Empty;
        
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
        
        // Farmer signature image captured as base64 string or DrawingView paths
        public string SignatureBase64 { get; set; } = string.Empty;
        
        public bool IsSynced { get; set; }
        public string WhatsAppStatus { get; set; } = "Pending"; // Pending, Sent, Error
        public string SunatGreNumber { get; set; } = string.Empty;
        public string SunatStatus { get; set; } = "Pending"; // Pending, Sent, Error

        public List<AcopioDetailDto> Details { get; set; } = new List<AcopioDetailDto>();
    }

    public class AcopioDetailDto
    {
        public Guid Id { get; set; }
        public Guid AcopioTicketId { get; set; }
        public int BagNumber { get; set; }
        public decimal Weight { get; set; }
    }

    public class SyncPushRequest
    {
        public List<AcopioTicketDto> Tickets { get; set; } = new List<AcopioTicketDto>();
    }

    public class SyncPushResponse
    {
        public bool Success { get; set; }
        public int SyncedCount { get; set; }
        public List<string> SyncErrors { get; set; } = new List<string>();
        // Map local ID to server generated values if needed
        public Dictionary<Guid, string> SyncedTicketGreNumbers { get; set; } = new Dictionary<Guid, string>();
    }

    public class SyncPullResponse
    {
        public List<FarmerDto> Farmers { get; set; } = new List<FarmerDto>();
        public List<FieldDto> Fields { get; set; } = new List<FieldDto>();
        public List<ProductDto> Products { get; set; } = new List<ProductDto>();
        public List<TransportUnitDto> TransportUnits { get; set; } = new List<TransportUnitDto>();
    }
}
