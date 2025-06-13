using IQSMART.Shared.Data;
using IQSMART.Shared.Repository.IRepository;
using IQSMART.Shared.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository
{

    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _db;

        private readonly IPasswordHasher<User> _passwordHasher;

        public UserRepository(ApplicationDbContext db, IPasswordHasher<User> passwordHasher) : base(db)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        public async Task<User?> GetUserByEmailAndUsernameAsync(string username)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<User> RegisterUserAsync(RegisterModel model)
        {
            var user = new User
            {
                UserName = model.UserName,
                email_id = model.Email_Id,
                PhoneNumber = model.PhoneNumber,
                Role = model.Role,
                IsActive = true
            };

            user.UserPassword = _passwordHasher.HashPassword(user, model.UserPassword);
            await _db.Users.AddAsync(user);
            return user;
        }

        public async Task<User> UpdateFromRegisterModelAsync(RegisterModel model)
        {
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.UserId == model.UserId);
            if (existingUser != null)
            {
                existingUser.UserName = model.UserName;
                existingUser.email_id = model.Email_Id;
                existingUser.PhoneNumber = model.PhoneNumber;
                existingUser.Role = model.Role;

                if (!string.IsNullOrWhiteSpace(model.UserPassword))
                {
                    existingUser.UserPassword = _passwordHasher.HashPassword(existingUser, model.UserPassword);
                }

                return existingUser;
            }

            return new User();
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == username && u.IsActive);
            if (user == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.UserPassword, password);
            return result == PasswordVerificationResult.Success ? user : null;
        }
    }

}
