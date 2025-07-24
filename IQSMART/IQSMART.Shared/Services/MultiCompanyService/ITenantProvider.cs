using IQSMART.Shared.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
