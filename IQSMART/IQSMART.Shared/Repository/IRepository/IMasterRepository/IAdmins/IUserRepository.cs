using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
