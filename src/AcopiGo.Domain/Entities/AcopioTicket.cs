using System;
using System.Collections.Generic;

namespace AcopiGo.Domain.Entities
{
    public class AcopioTicket
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string SupervisorId { get; set; } = string.Empty;
        
        public Guid FarmerId { get; set; }
        public Farmer? Farmer { get; set; }
        
        public Guid FieldId { get; set; }
        public Field? Field { get; set; }
        
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }
        
        public Guid TransportUnitId { get; set; }
        public TransportUnit? TransportUnit { get; set; }
        
        public DateTime Date { get; set; }
        public decimal TarePerBag { get; set; }
        public int TotalBags { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal TotalTare { get; set; }
        public decimal NetWeight { get; set; }
        
        public string SignatureBase64 { get; set; } = string.Empty;
        
        public bool IsSynced { get; set; }
        public string WhatsAppStatus { get; set; } = "Pending"; // Pending, Sent, Error
        public string SunatGreNumber { get; set; } = string.Empty;
        public string SunatStatus { get; set; } = "Pending"; // Pending, Sent, Error

        public ICollection<AcopioDetail> Details { get; set; } = new List<AcopioDetail>();
    }
}
