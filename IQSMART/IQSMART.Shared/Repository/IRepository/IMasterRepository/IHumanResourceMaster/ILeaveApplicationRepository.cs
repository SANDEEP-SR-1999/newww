using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster
{
    public interface ILeaveApplicationRepository : IRepository<LeaveApplication>
    {
        Task<string> GenerateLeaveApplicationNoAsync();
        Task<List<LeaveApplication>> GetPendingByLevelAsync(string Level);
    }
}
