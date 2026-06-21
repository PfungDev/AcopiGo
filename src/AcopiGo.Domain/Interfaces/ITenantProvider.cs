using System;

namespace AcopiGo.Domain.Interfaces
{
    public interface ITenantProvider
    {
        Guid? TenantId { get; }
    }
}
