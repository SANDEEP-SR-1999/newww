using IQSMART.Shared.Data;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IQSMART.Shared.Services.MultiCompanyService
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
            if (_cached != null)
                return _cached;

            try
            {
                // ✅ 1. For Web (host-based)
                var host = _httpContextAccessor?.HttpContext?.Request?.Host.Host;
                if (!string.IsNullOrEmpty(host))
                {
                    _cached = _masterDb.Tenants.FirstOrDefault(t => t.Hostname == host);
                    if (_cached != null)
                    {
                        Console.WriteLine($"[TenantProvider] Resolved tenant from host: {host}");
                        return _cached;
                    }
                }

                // ✅ 2. For Desktop (tenant.json)
                var config = LoadTenantConfigFromJson();
                if (config != null)
                {
                    _cached = _masterDb.Tenants.FirstOrDefault(t =>
                        !string.IsNullOrWhiteSpace(config.Tenant) && t.Name == config.Tenant ||
                        !string.IsNullOrWhiteSpace(config.HostName) && t.Hostname == config.HostName);

                    if (_cached != null)
                    {
                        Console.WriteLine($"[TenantProvider] Resolved tenant from tenant.json: Name = {config.Tenant}, HostName = {config.HostName}");
                        return _cached;
                    }
                }

                Console.WriteLine("[TenantProvider] Tenant could not be determined.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TenantProvider] Error while resolving tenant: {ex.Message}");
            }

            return null;
        }

        public void SetTenant(string tenantNameOrHost)
        {
            _manualTenant = tenantNameOrHost;
            _cached = null;
        }

        private TenantConfig LoadTenantConfigFromJson()
        {
            try
            {
                var basePath = AppContext.BaseDirectory;
                var filePath = Path.Combine(basePath, "wwwroot", "config", "tenant.json");

                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"[TenantProvider] tenant.json not found at: {filePath}");
                    return null;
                }

                var json = File.ReadAllText(filePath);
                var tenantConfig = JsonSerializer.Deserialize<TenantConfig>(json);
                return tenantConfig;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TenantProvider] Error reading tenant.json: {ex.Message}");
                return null;
            }
        }

        private class TenantConfig
        {
            public string Tenant { get; set; }
            public string HostName { get; set; }
        }
    }
}
