using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.AdminRepository
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly CurrentUserService _currentUserService;

        public UserRepository(
            ApplicationDbContext db,
            IPasswordHasher<User> passwordHasher,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _passwordHasher = passwordHasher;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<User?> GetUserByUserNameAsync(string username)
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
                IsActive = true,
                UserPassword = _passwordHasher.HashPassword(null!, model.UserPassword)
            };

            await _db.Users.AddAsync(user);
            return user;
        }

        public async Task<User?> GetUsernameByIdAsync(int userId)
        {
            return await _db.Users
                            .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<User> UpdateFromRegisterModelAsync(RegisterModel model)
        {
            try
            {
                var existing = await _db.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.UserId == model.UserId);

                if (existing == null)
                    return new User();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                // Track changes
                LogIfChanged(nameof(existing.UserName), existing.UserName, model.UserName);
                LogIfChanged(nameof(existing.email_id), existing.email_id, model.Email_Id);
                LogIfChanged(nameof(existing.PhoneNumber), existing.PhoneNumber, model.PhoneNumber);
                LogIfChanged(nameof(existing.Role), existing.Role, model.Role);

                if (!string.IsNullOrWhiteSpace(model.UserPassword))
                {
                    changes.AppendLine("UserPassword: '[PROTECTED]' → '[PROTECTED]'");
                }

                if (changes.Length > 0)
                {
                    var trackedUser = await _db.Users.FirstOrDefaultAsync(u => u.UserId == model.UserId);
                    if (trackedUser != null)
                    {
                        trackedUser.UserName = model.UserName;
                        trackedUser.email_id = model.Email_Id;
                        trackedUser.PhoneNumber = model.PhoneNumber;
                        trackedUser.Role = model.Role;

                        if (!string.IsNullOrWhiteSpace(model.UserPassword))
                        {
                            trackedUser.UserPassword = _passwordHasher.HashPassword(trackedUser, model.UserPassword);
                        }

                        await _db.SaveChangesAsync();

                        await _loggingService.LogUserAction(
                            UserName: await _currentUserService.GetUsernameAsync(),
                            Machine: _currentUserService.MachineName,
                            IP_Address: _currentUserService.IpAddress,
                            screen: "User Master",
                            action: "User data modified",
                            additionalInfo: changes.ToString()
                        );

                        return trackedUser;
                    }
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"An error occurred in {nameof(UpdateFromRegisterModelAsync)}.");
                return new User();
            }
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == username && u.IsActive);
            if (user == null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.UserPassword, password);
            return result == PasswordVerificationResult.Success ? user : null;
        }
    }
}
