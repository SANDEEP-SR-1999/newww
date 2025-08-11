using IQSMART.Shared.Data;

namespace IQSMART.Shared.Services.MultiCompanyService
{
    public interface ITenantProvider
    {
        TenantInfo GetCurrentTenant();
        void SetTenant(string tenantNameOrHost); // for MAUI
        string GetTenantLogoPath();
        string GetTenantCorrespondenceUploadPath();
    }
}
