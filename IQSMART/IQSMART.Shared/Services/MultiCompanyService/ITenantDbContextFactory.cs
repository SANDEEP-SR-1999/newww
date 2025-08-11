using IQSMART.Shared.Data;

namespace IQSMART.Shared.Services.MultiCompanyService
{
    public interface ITenantDbContextFactory
    {
        ApplicationDbContext CreateDbContext(string connectionString);
    }
}
