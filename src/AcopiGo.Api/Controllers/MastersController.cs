using AcopiGo.Domain.Entities;
using AcopiGo.Domain.Interfaces;
using AcopiGo.Infrastructure.Data;
using AcopiGo.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AcopiGo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "TenantAdmin,Supervisor")]
    public class MastersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITenantProvider _tenantProvider;

        public MastersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ITenantProvider tenantProvider)
        {
            _context = context;
            _userManager = userManager;
            _tenantProvider = tenantProvider;
        }

        #region Farmers (Agricultores)
        [HttpGet("farmers")]
        public async Task<ActionResult<IEnumerable<FarmerDto>>> GetFarmers()
        {
            var farmers = await _context.Farmers.ToListAsync();
            return Ok(farmers.Select(f => new FarmerDto
            {
                Id = f.Id,
                TenantId = f.TenantId,
                DocumentNumber = f.DocumentNumber,
                Name = f.Name,
                Phone = f.Phone,
                Email = f.Email,
                IsActive = f.IsActive
            }));
        }

        [HttpPost("farmers")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<ActionResult<FarmerDto>> CreateFarmer([FromBody] FarmerDto dto)
        {
            var farmer = new Farmer
            {
                Id = Guid.NewGuid(),
                DocumentNumber = dto.DocumentNumber,
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                IsActive = true
            };
            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();

            dto.Id = farmer.Id;
            dto.TenantId = farmer.TenantId;
            return Ok(dto);
        }

        [HttpPut("farmers/{id}")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> UpdateFarmer(Guid id, [FromBody] FarmerDto dto)
        {
            var farmer = await _context.Farmers.FirstOrDefaultAsync(f => f.Id == id);
            if (farmer == null) return NotFound();

            farmer.DocumentNumber = dto.DocumentNumber;
            farmer.Name = dto.Name;
            farmer.Phone = dto.Phone;
            farmer.Email = dto.Email;
            farmer.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("farmers/{id}")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> DeleteFarmer(Guid id)
        {
            var farmer = await _context.Farmers.FirstOrDefaultAsync(f => f.Id == id);
            if (farmer == null) return NotFound();

            _context.Farmers.Remove(farmer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region Fields (Campos)
        [HttpGet("fields")]
        public async Task<ActionResult<IEnumerable<FieldDto>>> GetFields()
        {
            var fields = await _context.Fields.Include(f => f.Farmer).ToListAsync();
            return Ok(fields.Select(f => new FieldDto
            {
                Id = f.Id,
                TenantId = f.TenantId,
                FarmerId = f.FarmerId,
                FarmerName = f.Farmer?.Name ?? "Desconocido",
                Name = f.Name,
                Location = f.Location
            }));
        }

        [HttpPost("fields")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<ActionResult<FieldDto>> CreateField([FromBody] FieldDto dto)
        {
            var field = new Field
            {
                Id = Guid.NewGuid(),
                FarmerId = dto.FarmerId,
                Name = dto.Name,
                Location = dto.Location
            };
            _context.Fields.Add(field);
            await _context.SaveChangesAsync();

            var savedField = await _context.Fields.Include(f => f.Farmer).FirstAsync(f => f.Id == field.Id);
            dto.Id = savedField.Id;
            dto.TenantId = savedField.TenantId;
            dto.FarmerName = savedField.Farmer?.Name ?? string.Empty;
            return Ok(dto);
        }

        [HttpPut("fields/{id}")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> UpdateField(Guid id, [FromBody] FieldDto dto)
        {
            var field = await _context.Fields.FirstOrDefaultAsync(f => f.Id == id);
            if (field == null) return NotFound();

            field.FarmerId = dto.FarmerId;
            field.Name = dto.Name;
            field.Location = dto.Location;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("fields/{id}")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> DeleteField(Guid id)
        {
            var field = await _context.Fields.FirstOrDefaultAsync(f => f.Id == id);
            if (field == null) return NotFound();

            _context.Fields.Remove(field);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region Products (Productos)
        [HttpGet("products")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products.Select(p => new ProductDto
            {
                Id = p.Id,
                TenantId = p.TenantId,
                Name = p.Name,
                UnitOfMeasure = p.UnitOfMeasure,
                BasePricePerKg = p.BasePricePerKg
            }));
        }

        [HttpPost("products")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] ProductDto dto)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                UnitOfMeasure = dto.UnitOfMeasure,
                BasePricePerKg = dto.BasePricePerKg
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            dto.Id = product.Id;
            dto.TenantId = product.TenantId;
            return Ok(dto);
        }

        [HttpPut("products/{id}")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] ProductDto dto)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            product.Name = dto.Name;
            product.UnitOfMeasure = dto.UnitOfMeasure;
            product.BasePricePerKg = dto.BasePricePerKg;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("products/{id}")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region TransportUnits (Camiones)
        [HttpGet("transportunits")]
        public async Task<ActionResult<IEnumerable<TransportUnitDto>>> GetTransportUnits()
        {
            var units = await _context.TransportUnits.ToListAsync();
            return Ok(units.Select(t => new TransportUnitDto
            {
                Id = t.Id,
                TenantId = t.TenantId,
                PlateNumber = t.PlateNumber,
                DriverName = t.DriverName,
                DriverLicense = t.DriverLicense,
                BrandModel = t.BrandModel
            }));
        }

        [HttpPost("transportunits")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<ActionResult<TransportUnitDto>> CreateTransportUnit([FromBody] TransportUnitDto dto)
        {
            var unit = new TransportUnit
            {
                Id = Guid.NewGuid(),
                PlateNumber = dto.PlateNumber,
                DriverName = dto.DriverName,
                DriverLicense = dto.DriverLicense,
                BrandModel = dto.BrandModel
            };
            _context.TransportUnits.Add(unit);
            await _context.SaveChangesAsync();

            dto.Id = unit.Id;
            dto.TenantId = unit.TenantId;
            return Ok(dto);
        }

        [HttpPut("transportunits/{id}")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> UpdateTransportUnit(Guid id, [FromBody] TransportUnitDto dto)
        {
            var unit = await _context.TransportUnits.FirstOrDefaultAsync(t => t.Id == id);
            if (unit == null) return NotFound();

            unit.PlateNumber = dto.PlateNumber;
            unit.DriverName = dto.DriverName;
            unit.DriverLicense = dto.DriverLicense;
            unit.BrandModel = dto.BrandModel;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("transportunits/{id}")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> DeleteTransportUnit(Guid id)
        {
            var unit = await _context.TransportUnits.FirstOrDefaultAsync(t => t.Id == id);
            if (unit == null) return NotFound();

            _context.TransportUnits.Remove(unit);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        #endregion

        #region Supervisors
        [HttpGet("supervisors")]
        public async Task<ActionResult<IEnumerable<dynamic>>> GetSupervisors()
        {
            var currentTenantId = _tenantProvider.TenantId;
            if (!currentTenantId.HasValue) return BadRequest();

            // IgnoreQueryFilters to retrieve users for this tenant globally
            var supervisors = await _userManager.Users
                .IgnoreQueryFilters()
                .Where(u => u.TenantId == currentTenantId.Value && u.Role == "Supervisor")
                .ToListAsync();

            return Ok(supervisors.Select(s => new
            {
                s.Id,
                s.UserName,
                s.Email,
                s.FullName,
                s.PhoneNumber
            }));
        }

        [HttpPost("supervisors")]
        [Authorize(Roles = "TenantAdmin")]
        public async Task<IActionResult> CreateSupervisor([FromBody] LoginRequest req)
        {
            var currentTenantId = _tenantProvider.TenantId;
            if (!currentTenantId.HasValue) return BadRequest();

            var supervisorUser = new ApplicationUser
            {
                UserName = req.Username,
                Email = req.Username,
                FullName = req.Username.Split('@')[0],
                EmailConfirmed = true,
                Role = "Supervisor",
                TenantId = currentTenantId.Value
            };

            var result = await _userManager.CreateAsync(supervisorUser, req.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            await _userManager.AddToRoleAsync(supervisorUser, "Supervisor");
            return Ok(new { message = "Supervisor creado con éxito" });
        }
        #endregion
    }
}
