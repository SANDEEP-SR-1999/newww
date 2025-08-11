using IQSMART.Shared.Data.Master.Admin_Module;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdmins
{
    public interface IUserAuthorityRepository : IRepository<UserAuthority>
    {
        Task<IEnumerable<UserAuthority>> GetAllWithUserAsync();
    }
}
