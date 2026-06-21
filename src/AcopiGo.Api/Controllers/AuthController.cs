using AcopiGo.Domain.Entities;
using AcopiGo.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AcopiGo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly Infrastructure.Data.ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            Infrastructure.Data.ApplicationDbContext context,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Username) ?? await _userManager.FindByEmailAsync(request.Username);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized(new LoginResponse { Success = false, ErrorMessage = "Usuario o contraseña incorrectos." });
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.Count > 0 ? roles[0] : "Supervisor";

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Role, role),
                new Claim("user_id", user.Id),
                new Claim("full_name", user.FullName)
            };

            if (user.TenantId.HasValue)
            {
                claims.Add(new Claim("tenant_id", user.TenantId.Value.ToString()));
            }

            var keyStr = _configuration["Jwt:Key"] ?? "AcopiGoSuperSecretEncryptionKey12345!";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiry = DateTime.UtcNow.AddDays(7);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? "AcopiGoServer",
                audience: _configuration["Jwt:Audience"] ?? "AcopiGoClients",
                claims: claims,
                expires: expiry,
                signingCredentials: creds
            );

            return Ok(new LoginResponse
            {
                Success = true,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = expiry,
                Role = role,
                TenantId = user.TenantId?.ToString() ?? string.Empty,
                FullName = user.FullName
            });
        }

        [HttpPost("register-tenant")]
        public async Task<ActionResult<RegisterTenantResponse>> RegisterTenant([FromBody] RegisterTenantRequest request)
        {
            // Verify if tenant name or RUC already exists
            // Ignore multitenant filter for checking global uniqueness
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var tenantExists = await _userManager.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == request.AdminEmail);
                    if (tenantExists)
                    {
                        return BadRequest(new RegisterTenantResponse { Success = false, ErrorMessage = "El correo del administrador ya está registrado." });
                    }

                    var tenant = new Tenant
                    {
                        Id = Guid.NewGuid(),
                        Name = request.TenantName,
                        Ruc = request.Ruc,
                        SubscriptionStatus = "Active",
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Tenants.Add(tenant);
                    await _context.SaveChangesAsync();

                    var adminUser = new ApplicationUser
                    {
                        UserName = request.AdminEmail,
                        Email = request.AdminEmail,
                        FullName = request.AdminFullName,
                        EmailConfirmed = true,
                        Role = "TenantAdmin",
                        TenantId = tenant.Id
                    };

                    var createResult = await _userManager.CreateAsync(adminUser, request.AdminPassword);
                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join(" ", System.Linq.Enumerable.Select(createResult.Errors, e => e.Description));
                        await transaction.RollbackAsync();
                        return BadRequest(new RegisterTenantResponse { Success = false, ErrorMessage = $"Error al crear administrador: {errors}" });
                    }

                    await _userManager.AddToRoleAsync(adminUser, "TenantAdmin");
                    await transaction.CommitAsync();

                    return Ok(new RegisterTenantResponse
                    {
                        Success = true,
                        TenantId = tenant.Id.ToString(),
                        AdminUserId = adminUser.Id
                    });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, new RegisterTenantResponse { Success = false, ErrorMessage = ex.Message });
                }
            }
        }
    }
}
