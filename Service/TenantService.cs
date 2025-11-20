using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace MyApi.Service
{
    public class TenantService : ITenantService
    {
        private readonly TenantSetting _tenantSetting;
        private Tenant? _currentTenant;
        private HttpContext? _httpContext;
        public TenantService(IHttpContextAccessor ContextAccessor,IOptions<TenantSetting> tenantSetting)
        {
            _httpContext = ContextAccessor.HttpContext;
            _tenantSetting = tenantSetting.Value;
            if (_httpContext != null)
            {
                if (_httpContext.Request.Headers.TryGetValue("Tenant", out var tenantId))
                {
                    SetCurrentTenant(tenantId!);
                }else
                {
                    throw new Exception("Tenant not found");
                }
            }
           
        }

        public string? GetConnectionString()
        {
            var currnetConnectionString = _currentTenant is null ? _tenantSetting.Default.ConnectionString : _currentTenant.ConnectionString;
            
            return currnetConnectionString;
        }

        public string? GetDatabaseProvider()
        {
           return _tenantSetting.Default.DBprovider;
        }

        public Tenant? GetTenant()
        {
            return _currentTenant;
        }
        private void SetCurrentTenant(String tenantId)
        {
            _currentTenant = _tenantSetting.Tenants.FirstOrDefault(x => x.TId == tenantId);
                    if(_currentTenant == null)
                    {
                        throw new Exception("Tenant invalid ID");
                    }
                    if (string.IsNullOrEmpty(_currentTenant.ConnectionString))
                    {
                        _currentTenant.ConnectionString = _tenantSetting.Default.ConnectionString;
                    }
        }
    }
}