using AcopiGo.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace AcopiGo.Infrastructure.Services
{
    public class MockSunatService : ISunatService
    {
        private readonly ILogger<MockSunatService> _logger;

        public MockSunatService(ILogger<MockSunatService> _logger)
        {
            this._logger = _logger;
        }

        public async Task<GreRegistrationResult> RegisterGreAsync(Guid ticketId, string tenantRuc, string farmerDoc, string driverLicense, string plateNumber, decimal netWeight, string productName)
        {
            _logger.LogInformation("--- SIMULACIÓN REGISTRO DE GRE A SUNAT ---");
            _logger.LogInformation($"Empresa emisora RUC: {tenantRuc}");
            _logger.LogInformation($"Proveedor/Agricultor Doc: {farmerDoc}");
            _logger.LogInformation($"Vehículo Placa: {plateNumber}, Chofer Licencia: {driverLicense}");
            _logger.LogInformation($"Carga: {netWeight} Kg de {productName}");
            _logger.LogInformation("Estructurando XML conforme al estándar de SUNAT...");
            _logger.LogInformation("Llamando a la API interna de firma digital preexistente...");
            
            await Task.Delay(150); // Simulate network latency

            var randomSerial = new Random().Next(100000, 999999);
            var greNumber = $"T001-{randomSerial:D8}";
            
            _logger.LogInformation($"XML firmado exitosamente. Número de GRE emitido: {greNumber}");
            _logger.LogInformation("-------------------------------------------");

            return new GreRegistrationResult
            {
                Success = true,
                GreNumber = greNumber
            };
        }
    }
}
