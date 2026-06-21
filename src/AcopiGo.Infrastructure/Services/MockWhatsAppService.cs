using AcopiGo.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace AcopiGo.Infrastructure.Services
{
    public class MockWhatsAppService : IWhatsAppService
    {
        private readonly ILogger<MockWhatsAppService> _logger;

        public MockWhatsAppService(ILogger<MockWhatsAppService> _logger)
        {
            this._logger = _logger;
        }

        public async Task<bool> SendTicketAsync(string phoneNumber, string farmerName, string ticketNumber, decimal netWeight, string productName)
        {
            _logger.LogInformation("--- SIMULACIÓN DE TICKET WHATSAPP ---");
            _logger.LogInformation($"Enviando WhatsApp a {phoneNumber} ({farmerName})");
            _logger.LogInformation($"Mensaje: ¡Hola {farmerName}! Tu acopio ha sido registrado con el Ticket N° {ticketNumber}. Detalle: {netWeight} Kg de {productName}. ¡Gracias por confiar en AcopiGO!");
            _logger.LogInformation("--------------------------------------");

            await Task.Delay(100); // Simulate network latency
            return true;
        }
    }
}
