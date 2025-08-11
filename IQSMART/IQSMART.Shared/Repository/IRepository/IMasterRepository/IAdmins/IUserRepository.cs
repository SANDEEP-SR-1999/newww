using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.ViewModels;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetUserByUserNameAsync(string username);
        Task<User> RegisterUserAsync(RegisterModel model);
        Task<User> UpdateFromRegisterModelAsync(RegisterModel model);
        Task<User?> LoginAsync(string username, string password);
        Task<User?> GetUsernameByIdAsync(int userId);

        Task UpdateLevelAuthorizationAsync(int userId, bool isEnabled);

    }

}
