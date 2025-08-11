using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster
{
    public interface IStaffEmergencyRepository : IRepository<StaffEmergency>
    {
        Task<bool> ExistsByNameAsync(string Name, int? excludeId = null);
        Task DeleteByStaffIdAsync(int staffId);

    }
}
