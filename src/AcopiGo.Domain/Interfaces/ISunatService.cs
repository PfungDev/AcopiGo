using System;
using System.Threading.Tasks;

namespace AcopiGo.Domain.Interfaces
{
    public class GreRegistrationResult
    {
        public bool Success { get; set; }
        public string GreNumber { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public interface ISunatService
    {
        Task<GreRegistrationResult> RegisterGreAsync(Guid ticketId, string tenantRuc, string farmerDoc, string driverLicense, string plateNumber, decimal netWeight, string productName);
    }
}
