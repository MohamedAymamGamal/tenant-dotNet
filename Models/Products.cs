using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyApi.Interface;

namespace MyApi.Models
{
    public class Products : IMustHaveTenant
    {
        public int id { get; set; }
        public string Name { get; set; } = null!; 
        public string Description { get; set;} = null!;

        public int Rate { get; set; }
        public string TenantId { get; set; } = null!;
    }
}