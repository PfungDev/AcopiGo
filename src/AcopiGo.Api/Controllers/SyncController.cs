using AcopiGo.Domain.Entities;
using AcopiGo.Domain.Interfaces;
using AcopiGo.Infrastructure.Data;
using AcopiGo.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AcopiGo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Supervisor,TenantAdmin")]
    public class SyncController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ITenantProvider _tenantProvider;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWhatsAppService _whatsAppService;
        private readonly ISunatService _sunatService;
        private readonly ILogger<SyncController> _logger;

        public SyncController(
            ApplicationDbContext context,
            ITenantProvider tenantProvider,
            UserManager<ApplicationUser> userManager,
            IWhatsAppService whatsAppService,
            ISunatService sunatService,
            ILogger<SyncController> logger)
        {
            _context = context;
            _tenantProvider = tenantProvider;
            _userManager = userManager;
            _whatsAppService = whatsAppService;
            _sunatService = sunatService;
            _logger = logger;
        }

        [HttpGet("pull")]
        public async Task<ActionResult<SyncPullResponse>> Pull()
        {
            var currentTenantId = _tenantProvider.TenantId;
            if (!currentTenantId.HasValue) return BadRequest(new { message = "Falta TenantId." });

            var farmers = await _context.Farmers.Where(f => f.IsActive).ToListAsync();
            var fields = await _context.Fields.Include(f => f.Farmer).ToListAsync();
            var products = await _context.Products.ToListAsync();
            var transportUnits = await _context.TransportUnits.ToListAsync();

            return Ok(new SyncPullResponse
            {
                Farmers = farmers.Select(f => new FarmerDto
                {
                    Id = f.Id,
                    TenantId = f.TenantId,
                    DocumentNumber = f.DocumentNumber,
                    Name = f.Name,
                    Phone = f.Phone,
                    Email = f.Email,
                    IsActive = f.IsActive
                }).ToList(),

                Fields = fields.Select(f => new FieldDto
                {
                    Id = f.Id,
                    TenantId = f.TenantId,
                    FarmerId = f.FarmerId,
                    FarmerName = f.Farmer?.Name ?? string.Empty,
                    Name = f.Name,
                    Location = f.Location
                }).ToList(),

                Products = products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    TenantId = p.TenantId,
                    Name = p.Name,
                    UnitOfMeasure = p.UnitOfMeasure,
                    BasePricePerKg = p.BasePricePerKg
                }).ToList(),

                TransportUnits = transportUnits.Select(t => new TransportUnitDto
                {
                    Id = t.Id,
                    TenantId = t.TenantId,
                    PlateNumber = t.PlateNumber,
                    DriverName = t.DriverName,
                    DriverLicense = t.DriverLicense,
                    BrandModel = t.BrandModel
                }).ToList()
            });
        }

        [HttpPost("push")]
        public async Task<ActionResult<SyncPushResponse>> Push([FromBody] SyncPushRequest request)
        {
            var currentTenantId = _tenantProvider.TenantId;
            if (!currentTenantId.HasValue) return BadRequest(new { message = "Falta TenantId." });

            var response = new SyncPushResponse { Success = true };
            var tenant = await _context.Tenants.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == currentTenantId.Value);
            var tenantRuc = tenant?.Ruc ?? "20000000000";

            foreach (var ticketDto in request.Tickets)
            {
                try
                {
                    // Check if ticket already exists in the database
                    var exists = await _context.AcopioTickets
                        .AnyAsync(t => t.Id == ticketDto.Id || t.TicketNumber == ticketDto.TicketNumber);

                    if (exists)
                    {
                        // Already exists, just skip or retrieve the GRE
                        var existingTicket = await _context.AcopioTickets
                            .FirstOrDefaultAsync(t => t.Id == ticketDto.Id || t.TicketNumber == ticketDto.TicketNumber);
                        
                        if (existingTicket != null)
                        {
                            response.SyncedTicketGreNumbers[ticketDto.Id] = existingTicket.SunatGreNumber;
                        }
                        continue;
                    }

                    // Create new ticket entity
                    var ticket = new AcopioTicket
                    {
                        Id = ticketDto.Id == Guid.Empty ? Guid.NewGuid() : ticketDto.Id,
                        TenantId = currentTenantId.Value,
                        TicketNumber = ticketDto.TicketNumber,
                        SupervisorId = ticketDto.SupervisorId,
                        FarmerId = ticketDto.FarmerId,
                        FieldId = ticketDto.FieldId,
                        ProductId = ticketDto.ProductId,
                        TransportUnitId = ticketDto.TransportUnitId,
                        Date = ticketDto.Date,
                        TarePerBag = ticketDto.TarePerBag,
                        TotalBags = ticketDto.TotalBags,
                        GrossWeight = ticketDto.GrossWeight,
                        TotalTare = ticketDto.TotalTare,
                        NetWeight = ticketDto.NetWeight,
                        SignatureBase64 = ticketDto.SignatureBase64,
                        IsSynced = true,
                        WhatsAppStatus = "Pending",
                        SunatStatus = "Pending"
                    };

                    foreach (var detailDto in ticketDto.Details)
                    {
                        ticket.Details.Add(new AcopioDetail
                        {
                            Id = Guid.NewGuid(),
                            BagNumber = detailDto.BagNumber,
                            Weight = detailDto.Weight
                        });
                    }

                    _context.AcopioTickets.Add(ticket);
                    await _context.SaveChangesAsync();

                    // Load relations for WhatsApp and SUNAT
                    var farmer = await _context.Farmers.FindAsync(ticket.FarmerId);
                    var product = await _context.Products.FindAsync(ticket.ProductId);
                    var transport = await _context.TransportUnits.FindAsync(ticket.TransportUnitId);

                    // 1. WhatsApp simulation
                    var waSuccess = await _whatsAppService.SendTicketAsync(
                        farmer?.Phone ?? "+51999999999",
                        farmer?.Name ?? "Agricultor",
                        ticket.TicketNumber,
                        ticket.NetWeight,
                        product?.Name ?? "Producto"
                    );
                    ticket.WhatsAppStatus = waSuccess ? "Sent" : "Error";

                    // 2. SUNAT simulation
                    var greResult = await _sunatService.RegisterGreAsync(
                        ticket.Id,
                        tenantRuc,
                        farmer?.DocumentNumber ?? "00000000",
                        transport?.DriverLicense ?? "Q00000000",
                        transport?.PlateNumber ?? "ABC-000",
                        ticket.NetWeight,
                        product?.Name ?? "Producto"
                    );

                    if (greResult.Success)
                    {
                        ticket.SunatGreNumber = greResult.GreNumber;
                        ticket.SunatStatus = "Processed";
                        response.SyncedTicketGreNumbers[ticketDto.Id] = greResult.GreNumber;
                    }
                    else
                    {
                        ticket.SunatStatus = "Error";
                        _logger.LogError($"Error al procesar GRE en SUNAT para ticket {ticket.TicketNumber}: {greResult.ErrorMessage}");
                    }

                    await _context.SaveChangesAsync();
                    response.SyncedCount++;
                }
                catch (Exception ex)
                {
                    response.Success = false;
                    response.SyncErrors.Add($"Error en ticket {ticketDto.TicketNumber}: {ex.Message}");
                    _logger.LogError(ex, $"Error procesando sync push para ticket {ticketDto.TicketNumber}");
                }
            }

            return Ok(response);
        }

        [HttpGet("tickets")]
        public async Task<ActionResult<IEnumerable<AcopioTicketDto>>> GetTickets()
        {
            var tickets = await _context.AcopioTickets
                .Include(t => t.Farmer)
                .Include(t => t.Field)
                .Include(t => t.Product)
                .Include(t => t.TransportUnit)
                .OrderByDescending(t => t.Date)
                .ToListAsync();

            return Ok(tickets.Select(t => new AcopioTicketDto
            {
                Id = t.Id,
                TenantId = t.TenantId,
                TicketNumber = t.TicketNumber,
                SupervisorId = t.SupervisorId,
                FarmerId = t.FarmerId,
                FarmerName = t.Farmer?.Name ?? "Desconocido",
                FarmerPhone = t.Farmer?.Phone ?? string.Empty,
                FieldId = t.FieldId,
                FieldName = t.Field?.Name ?? "Desconocido",
                ProductId = t.ProductId,
                ProductName = t.Product?.Name ?? "Desconocido",
                UnitOfMeasure = t.Product?.UnitOfMeasure ?? "Kg",
                TransportUnitId = t.TransportUnitId,
                PlateNumber = t.TransportUnit?.PlateNumber ?? "Desconocido",
                Date = t.Date,
                TarePerBag = t.TarePerBag,
                TotalBags = t.TotalBags,
                GrossWeight = t.GrossWeight,
                TotalTare = t.TotalTare,
                NetWeight = t.NetWeight,
                SignatureBase64 = t.SignatureBase64,
                IsSynced = t.IsSynced,
                WhatsAppStatus = t.WhatsAppStatus,
                SunatGreNumber = t.SunatGreNumber,
                SunatStatus = t.SunatStatus
            }));
        }
    }
}
