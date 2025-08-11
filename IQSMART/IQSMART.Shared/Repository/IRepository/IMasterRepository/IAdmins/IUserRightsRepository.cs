using IQSMART.Shared.Data.Master.Admin;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository
{
    public interface IUserRightsRepository : IRepository<UserRight>
    {
        Task<List<UserRight>> GetUserRightsWithScreensAsync(int userId);
    }
}
