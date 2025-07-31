using IQSMART.Shared.Data.Master.MasterScreeenManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings
{
    public interface IScreenManagementRepository : IRepository<ScreenManagement>
    {
        Task<bool> IsFeatureEnabledAsync(string screenName, string displayName);
    }
}
