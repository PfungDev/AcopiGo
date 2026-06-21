using System;

namespace AcopiGo.Domain.Entities
{
    public class AcopioDetail
    {
        public Guid Id { get; set; }
        public Guid AcopioTicketId { get; set; }
        public AcopioTicket? AcopioTicket { get; set; }
        public int BagNumber { get; set; }
        public decimal Weight { get; set; }
    }
}
