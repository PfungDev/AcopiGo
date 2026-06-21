using System.Threading.Tasks;

namespace AcopiGo.Domain.Interfaces
{
    public interface IWhatsAppService
    {
        Task<bool> SendTicketAsync(string phoneNumber, string farmerName, string ticketNumber, decimal netWeight, string productName);
    }
}
