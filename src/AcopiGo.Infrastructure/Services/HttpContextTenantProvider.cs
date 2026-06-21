using AcopiGo.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;

namespace AcopiGo.Infrastructure.Services
{
    public class HttpContextTenantProvider : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Guid? _manualTenantId;

        public HttpContextTenantProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? TenantId
        {
            get
            {
                if (_manualTenantId.HasValue)
                    return _manualTenantId;

                var user = _httpContextAccessor?.HttpContext?.User;
                if (user == null)
                    return null;

                var tenantClaim = user.FindFirst("tenant_id")?.Value;
                if (Guid.TryParse(tenantClaim, out var tenantId))
                {
                    return tenantId;
                }

                return null;
            }
        }

        public void SetTenantId(Guid tenantId)
        {
            _manualTenantId = tenantId;
        }
    }
}
