using IQSMART.Shared.Data;
using IQSMART.Shared.Services.MultiCompanyService;
using Microsoft.EntityFrameworkCore;

public class TenantDbContextFactory
{
    private readonly ITenantProvider _tenantProvider;

    public TenantDbContextFactory(ITenantProvider tenantProvider)
    {
        _tenantProvider = tenantProvider;
    }

    public ApplicationDbContext CreateDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(_tenantProvider.GetCurrentTenant().ConnectionString);
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}

