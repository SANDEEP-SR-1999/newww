using IQSMART.Shared.Data;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services
{
    public class TenantProvider : ITenantProvider
    {
        private readonly MasterDbContext _masterDb;
        private readonly IHttpContextAccessor? _httpContextAccessor;
        private TenantInfo _cached;
        private string _manualTenant = null;

        public TenantProvider(MasterDbContext masterDb, IHttpContextAccessor? httpContextAccessor = null)
        {
            _masterDb = masterDb;
            _httpContextAccessor = httpContextAccessor;
        }

        public TenantInfo GetCurrentTenant()
        {
            if (_cached != null) return _cached;

            if (_manualTenant != null)
            {
                _cached = _masterDb.Tenants.FirstOrDefault(t => t.Name == _manualTenant || t.Hostname == _manualTenant);
                return _cached ?? throw new Exception("Tenant not found");
            }

            var host = _httpContextAccessor?.HttpContext?.Request?.Host.Host;
            if (host == null) throw new Exception("Host not found");

            _cached = _masterDb.Tenants.FirstOrDefault(t => t.Hostname == host);
            return _cached ?? throw new Exception("Tenant not found for host");
        }


       

        public void SetTenant(string tenantNameOrHost)
        {
            _manualTenant = tenantNameOrHost;
            _cached = null; // force refresh
        }
    }

}
