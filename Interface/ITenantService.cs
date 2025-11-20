using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApi.Interface
{
    public interface ITenantService
    {
        public string? GetDatabaseProvider();
        public string? GetConnectionString();

        public Tenant? GetTenant();
    }   
}