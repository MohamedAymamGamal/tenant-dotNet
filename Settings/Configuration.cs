using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApi.Settings
{
    public class Configuration
    {
        public string DBprovider { get; set; } = null!;
        public string ConnectionString { get; set; } = null!;
    }
}