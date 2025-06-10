using IQSMART.Shared.Data;
using IQSMART.Shared.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository
{
    public interface IUserRepository
    {
        Task<User> CreateAsync(User obj);
        Task<User> UpdateAsync(User obj);
        Task<bool> DeleteAsync(int UserId);
        Task<User> GetAsync(int UserId);
        Task<IEnumerable<User>> GetAllAsync();

        // 🔐 Register and Update via ViewModel
        Task<User?> GetUserByEmailAndUsernameAsync(string email, string username);


        Task<User> RegisterUserAsync(RegisterModel model);
        Task<User> UpdateFromRegisterModelAsync(RegisterModel model);

        //Login 
        Task<User?> LoginAsync(string username, string password);
    }
}
