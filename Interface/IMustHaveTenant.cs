using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApi.Interface
{
    public interface IMustHaveTenant
    {
         string TenantId { get; set; }

    }
}