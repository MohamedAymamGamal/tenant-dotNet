using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApi.Settings
{
    public class TenantSetting
    {
        public Configuration Default { get; set; } = default!;
        public List<Tenant > Tenants { get; set; } = new();
    }
}