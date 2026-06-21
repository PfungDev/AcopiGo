using AcopiGo.Domain.Entities;
using AcopiGo.Domain.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace AcopiGo.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly ITenantProvider _tenantProvider;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantProvider tenantProvider)
            : base(options)
        {
            _tenantProvider = tenantProvider;
        }

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Farmer> Farmers { get; set; }
        public DbSet<Field> Fields { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<TransportUnit> TransportUnits { get; set; }
        public DbSet<AcopioTicket> AcopioTickets { get; set; }
        public DbSet<AcopioDetail> AcopioDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure multi-tenant global query filters
            builder.Entity<Farmer>().HasQueryFilter(f => !_tenantProvider.TenantId.HasValue || f.TenantId == _tenantProvider.TenantId.Value);
            builder.Entity<Field>().HasQueryFilter(f => !_tenantProvider.TenantId.HasValue || f.TenantId == _tenantProvider.TenantId.Value);
            builder.Entity<Product>().HasQueryFilter(p => !_tenantProvider.TenantId.HasValue || p.TenantId == _tenantProvider.TenantId.Value);
            builder.Entity<TransportUnit>().HasQueryFilter(t => !_tenantProvider.TenantId.HasValue || t.TenantId == _tenantProvider.TenantId.Value);
            builder.Entity<AcopioTicket>().HasQueryFilter(a => !_tenantProvider.TenantId.HasValue || a.TenantId == _tenantProvider.TenantId.Value);
            builder.Entity<AcopioDetail>().HasQueryFilter(d => !_tenantProvider.TenantId.HasValue || d.AcopioTicket != null && d.AcopioTicket.TenantId == _tenantProvider.TenantId.Value);

            // Configure decimal precisions
            builder.Entity<Product>().Property(p => p.BasePricePerKg).HasPrecision(18, 2);
            builder.Entity<AcopioTicket>().Property(t => t.TarePerBag).HasPrecision(18, 2);
            builder.Entity<AcopioTicket>().Property(t => t.GrossWeight).HasPrecision(18, 2);
            builder.Entity<AcopioTicket>().Property(t => t.TotalTare).HasPrecision(18, 2);
            builder.Entity<AcopioTicket>().Property(t => t.NetWeight).HasPrecision(18, 2);
            builder.Entity<AcopioDetail>().Property(d => d.Weight).HasPrecision(18, 2);

            // Configure relationships
            builder.Entity<Field>()
                .HasOne(f => f.Farmer)
                .WithMany()
                .HasForeignKey(f => f.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AcopioTicket>()
                .HasOne(t => t.Farmer)
                .WithMany()
                .HasForeignKey(t => t.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AcopioTicket>()
                .HasOne(t => t.Field)
                .WithMany()
                .HasForeignKey(t => t.FieldId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AcopioTicket>()
                .HasOne(t => t.Product)
                .WithMany()
                .HasForeignKey(t => t.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AcopioTicket>()
                .HasOne(t => t.TransportUnit)
                .WithMany()
                .HasForeignKey(t => t.TransportUnitId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AcopioDetail>()
                .HasOne(d => d.AcopioTicket)
                .WithMany(t => t.Details)
                .HasForeignKey(d => d.AcopioTicketId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public override int SaveChanges()
        {
            ApplyTenantId();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyTenantId();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyTenantId()
        {
            if (_tenantProvider.TenantId.HasValue)
            {
                foreach (var entry in ChangeTracker.Entries())
                {
                    if (entry.State == EntityState.Added)
                    {
                        var tenantIdProp = entry.Entity.GetType().GetProperty("TenantId");
                        if (tenantIdProp != null && tenantIdProp.CanWrite)
                        {
                            var currentValue = (Guid?)tenantIdProp.GetValue(entry.Entity);
                            if (currentValue == null || currentValue == Guid.Empty)
                            {
                                tenantIdProp.SetValue(entry.Entity, _tenantProvider.TenantId.Value);
                            }
                        }
                    }
                }
            }
        }
    }
}
