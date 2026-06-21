using AcopiGo.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AcopiGo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "TenantAdmin")]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var tickets = await _context.AcopioTickets
                .Include(t => t.Product)
                .Include(t => t.TransportUnit)
                .ToListAsync();

            var totalKg = tickets.Sum(t => t.NetWeight);
            var totalBags = tickets.Sum(t => t.TotalBags);
            var totalTickets = tickets.Count;
            
            // Assume 15% of tickets are liquidated, rest are pending liquidation (in transit or pending payment)
            var pendingLiquidations = tickets.Count(t => t.SunatStatus == "Processed"); // Or arbitrary logic
            var activeTrucks = tickets.Select(t => t.TransportUnitId).Distinct().Count();

            // Group by Product for charts
            var productGroups = tickets
                .GroupBy(t => t.Product?.Name ?? "Desconocido")
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalWeight = g.Sum(t => t.NetWeight),
                    TotalBags = g.Sum(t => t.TotalBags)
                })
                .ToList();

            // Group by Date for timeline
            var dailyGroups = tickets
                .GroupBy(t => t.Date.Date)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Weight = g.Sum(t => t.NetWeight)
                })
                .ToList();

            return Ok(new
            {
                TotalKg = totalKg,
                TotalBags = totalBags,
                TotalTickets = totalTickets,
                PendingLiquidations = pendingLiquidations,
                ActiveTrucks = activeTrucks,
                ProductStats = productGroups,
                DailyStats = dailyGroups
            });
        }
    }
}
