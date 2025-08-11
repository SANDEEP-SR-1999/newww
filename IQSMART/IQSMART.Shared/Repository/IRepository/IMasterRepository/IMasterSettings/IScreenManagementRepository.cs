using IQSMART.Shared.Data.Master.MasterScreeenManagement;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings
{
    public interface IScreenManagementRepository : IRepository<ScreenManagement>
    {
        Task<bool> IsFeatureEnabledAsync(string screenName, string displayName);
    }
}
