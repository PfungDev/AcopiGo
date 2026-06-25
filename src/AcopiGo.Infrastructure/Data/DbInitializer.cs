using AcopiGo.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AcopiGo.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Apply migrations automatically
            await context.Database.MigrateAsync();

            // Seed Roles
            string[] roles = { "SuperAdmin", "TenantAdmin", "Supervisor" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed SuperAdmin
            var superAdminEmail = "superadmin@acopigo.com";
            var superAdmin = await userManager.FindByEmailAsync(superAdminEmail);
            if (superAdmin == null)
            {
                superAdmin = new ApplicationUser
                {
                    UserName = superAdminEmail,
                    Email = superAdminEmail,
                    FullName = "Super Administrador",
                    EmailConfirmed = true,
                    Role = "SuperAdmin",
                    TenantId = null
                };
                var result = await userManager.CreateAsync(superAdmin, "SuperAdmin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                }
            }

            // Check if default tenant exists, if not, create
            var hasTenants = await context.Tenants.IgnoreQueryFilters().AnyAsync();
            if (!hasTenants)
            {
                var defaultTenant = new Tenant
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Corporación Agrícola del Norte",
                    Ruc = "20123456789",
                    SubscriptionStatus = "Active",
                    CreatedAt = DateTime.UtcNow
                };
                context.Tenants.Add(defaultTenant);
                await context.SaveChangesAsync();

                // Seed Tenant Admin
                var tenantAdminEmail = "admin@norte.com";
                var tenantAdmin = await userManager.FindByEmailAsync(tenantAdminEmail);
                if (tenantAdmin == null)
                {
                    tenantAdmin = new ApplicationUser
                    {
                        UserName = tenantAdminEmail,
                        Email = tenantAdminEmail,
                        FullName = "Pedro Pérez (Admin)",
                        EmailConfirmed = true,
                        Role = "TenantAdmin",
                        TenantId = defaultTenant.Id
                    };
                    var result = await userManager.CreateAsync(tenantAdmin, "TenantAdmin123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(tenantAdmin, "TenantAdmin");
                    }
                }

                // Seed Tenant Supervisor
                var supervisorEmail = "supervisor@norte.com";
                var supervisor = await userManager.FindByEmailAsync(supervisorEmail);
                if (supervisor == null)
                {
                    supervisor = new ApplicationUser
                    {
                        UserName = supervisorEmail,
                        Email = supervisorEmail,
                        FullName = "Carlos Campo (Supervisor)",
                        EmailConfirmed = true,
                        Role = "Supervisor",
                        TenantId = defaultTenant.Id
                    };
                    var result = await userManager.CreateAsync(supervisor, "Supervisor123!");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(supervisor, "Supervisor");
                    }
                }

                // Seed Farmers (ignore filters during seeding, context won't filter anyway since we're bypassing or using IgnoreQueryFilters)
                var farmer1 = new Farmer
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    TenantId = defaultTenant.Id,
                    Name = "Juan Pérez Ramos",
                    DocumentNumber = "10234567",
                    Phone = "+51987654321",
                    Email = "juan.perez@email.com",
                    IsActive = true
                };
                var farmer2 = new Farmer
                {
                    Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    TenantId = defaultTenant.Id,
                    Name = "María Condori Quispe",
                    DocumentNumber = "09876543",
                    Phone = "+51912345678",
                    Email = "maria.condori@email.com",
                    IsActive = true
                };
                context.Farmers.AddRange(farmer1, farmer2);

                // Seed Fields
                var field1 = new Field
                {
                    Id = Guid.Parse("c1c1c1c1-c1c1-c1c1-c1c1-c1c1c1c1c1c1"),
                    TenantId = defaultTenant.Id,
                    FarmerId = farmer1.Id,
                    Name = "Lote A1 - San Juan",
                    Location = "-6.1234, -77.5678"
                };
                var field2 = new Field
                {
                    Id = Guid.Parse("c2c2c2c2-c2c2-c2c2-c2c2-c2c2c2c2c2c2"),
                    TenantId = defaultTenant.Id,
                    FarmerId = farmer2.Id,
                    Name = "Lote B2 - La Encañada",
                    Location = "-6.5678, -78.1234"
                };
                context.Fields.AddRange(field1, field2);

                // Seed Products
                var product1 = new Product
                {
                    Id = Guid.Parse("e1e1e1e1-e1e1-e1e1-e1e1-e1e1e1e1e1e1"),
                    TenantId = defaultTenant.Id,
                    Name = "Café Pergamino Especial",
                    UnitOfMeasure = "Kg",
                    BasePricePerKg = 12.50m
                };
                var product2 = new Product
                {
                    Id = Guid.Parse("e2e2e2e2-e2e2-e2e2-e2e2-e2e2e2e2e2e2"),
                    TenantId = defaultTenant.Id,
                    Name = "Cacao Orgánico Premium",
                    UnitOfMeasure = "Kg",
                    BasePricePerKg = 8.90m
                };
                context.Products.AddRange(product1, product2);

                // Seed Transport Units
                var truck1 = new TransportUnit
                {
                    Id = Guid.Parse("f1f1f1f1-f1f1-f1f1-f1f1-f1f1f1f1f1f1"),
                    TenantId = defaultTenant.Id,
                    PlateNumber = "V8G-942",
                    DriverName = "Carlos Mendoza",
                    DriverLicense = "Q41234567",
                    BrandModel = "Volvo FMX"
                };
                var truck2 = new TransportUnit
                {
                    Id = Guid.Parse("f2f2f2f2-f2f2-f2f2-f2f2-f2f2f2f2f2f2"),
                    TenantId = defaultTenant.Id,
                    PlateNumber = "T5C-112",
                    DriverName = "José Diaz",
                    DriverLicense = "Q98765432",
                    BrandModel = "Toyota Hilux"
                };
                context.TransportUnits.AddRange(truck1, truck2);

                await context.SaveChangesAsync();
            }
        }
    }
}
