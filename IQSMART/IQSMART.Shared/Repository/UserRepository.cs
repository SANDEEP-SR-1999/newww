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

    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserRepository(ApplicationDbContext db, IPasswordHasher<User> passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        public async Task<User> CreateAsync(User obj)
        {
            await _db.Users.AddAsync(obj);
            await _db.SaveChangesAsync();
            return obj;
        }

        public async Task<bool> DeleteAsync(int UserCode)
        {
            var obj = await _db.Users.FirstOrDefaultAsync(u => u.UserId == UserCode);
            if (obj != null)
            {
                _db.Users.Remove(obj);
                return (await _db.SaveChangesAsync()) > 0;
            }
            return false;
        }

        public async Task<User> GetAsync(int UserCode)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.UserId == UserCode) ?? new User();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _db.Users.ToListAsync();
        }

        public async Task<User?> GetUserByEmailAndUsernameAsync(string email, string username)
        {
            return await _db.Users
                .FirstOrDefaultAsync(u => u.email_id  == email && u.UserName == username);
        }


        public async Task<User> UpdateAsync(User obj)
        {
            var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.UserId == obj.UserId);

            if (existingUser != null)
            {
                existingUser.UserName = obj.UserName;
                existingUser.email_id = obj.email_id;
                existingUser.PhoneNumber = obj.PhoneNumber;
                existingUser.Role = obj.Role;

                if (!string.IsNullOrWhiteSpace(obj.UserPassword))
                {
                    existingUser.UserPassword = _passwordHasher.HashPassword(existingUser, obj.UserPassword);
                }

                await _db.SaveChangesAsync();
                return existingUser;
            }

            return new User();
        }

        //  Register user from ViewModel
        public async Task<User> RegisterUserAsync(RegisterModel model)
        {
            var user = new User
            {
                UserName = model.UserName,
                UserPassword = "", // will be hashed below
                email_id = model.Email_Id,
                PhoneNumber = model.PhoneNumber,
                Role = model.Role,
                IsActive = true
            };

            user.UserPassword = _passwordHasher.HashPassword(user, model.UserPassword);

            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();

            return user;
        }

        //  Update user from ViewModel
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

                await _db.SaveChangesAsync();
                return existingUser;
            }

            return new User();
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == username && u.IsActive);
            if (user == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.UserPassword, password);
            if (result == PasswordVerificationResult.Success)
            {
                return user;
            }

            return null;
        }

    }
}
