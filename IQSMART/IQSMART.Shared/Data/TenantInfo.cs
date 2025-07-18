using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data
{
    public class TenantInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Hostname { get; set; }
        public string ConnectionString { get; set; }
    }
}
