using AcopiGo.Domain.Entities;
using AcopiGo.Infrastructure.Data;
using AcopiGo.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Roles = "SuperAdmin")]
    public class TenantController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TenantController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TenantDto>>> GetTenants()
        {
            var tenants = await _context.Tenants.IgnoreQueryFilters().ToListAsync();
            return Ok(tenants.Select(t => new TenantDto
            {
                Id = t.Id,
                Name = t.Name,
                Ruc = t.Ruc,
                SubscriptionStatus = t.SubscriptionStatus,
                CreatedAt = t.CreatedAt
            }));
        }

        [HttpPost("{id}/toggle-subscription")]
        public async Task<IActionResult> ToggleSubscription(Guid id)
        {
            var tenant = await _context.Tenants.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == id);
            if (tenant == null)
            {
                return NotFound(new { message = "Tenant no encontrado." });
            }

            tenant.SubscriptionStatus = tenant.SubscriptionStatus == "Active" ? "Suspended" : "Active";
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Suscripción del tenant '{tenant.Name}' ahora está '{tenant.SubscriptionStatus}'." });
        }
    }
}
