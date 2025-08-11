using DocumentFormat.OpenXml.InkML;
using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Pages.Master_Module_pages.UserRights_Pages;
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
            : base(db, loggingService)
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
        public async Task<User?> RegisterUserAsync(RegisterModel model)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                var user = new User
                {
                    UserName = model.UserName,
                    StaffId = model.StaffId,
                    IsViewOnly = model.IsViewOnly,
                    EmailId = model.EmailId,
                    PhoneNumber = model.PhoneNumber,
                    Role = model.Role,
                    IsActive = true,
                    EmailAppPassword = model.EmailAppPassword,
                    EmailServerName = model.EmailServerName,
                    EmailPortNo = model.EmailPortNo,
                    StateCodes = model.StateCodes,
                    CreatedBy = model.CreatedBy ?? await _currentUserService.GetUsernameAsync(),
                    CreatedDate = DateTime.Now,
                    UserPassword = _passwordHasher.HashPassword(null!, model.UserPassword)
                };

                await _db.Users.AddAsync(user);
                await _db.SaveChangesAsync();

                if (model.IsViewOnly)
                {
                    var allScreens = await _db.Screens.Select(s => s.ScreenCode).ToListAsync();

                    var defaultUserRights = allScreens.Select(screenCode => new UserRight
                    {
                        UserId = user.UserId,
                        ScreenCode = screenCode,
                        CanView = true,
                        CanCreate = false,
                        CanEdit = false,
                        CanDelete = false,
                        IsHide = false,
                        CreatedDate = DateTime.Now,
                        CreatedBy = user.CreatedBy,
                        Remarks = "Default rights assigned on user creation"
                    }).ToList();

                    await _db.UserRights.AddRangeAsync(defaultUserRights);
                    await _db.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return user;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                await _loggingService.LogDeveloperError(ex, $"An error occurred in {nameof(RegisterUserAsync)}.");
                return null;
            }
        }



        public async Task<User?> GetUsernameByIdAsync(int userId)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        }


        public async Task<User> UpdateFromRegisterModelAsync(RegisterModel model)
        {
            try
            {
                var trackedUser = await _db.Users.FirstOrDefaultAsync(u => u.UserId == model.UserId);
                if (trackedUser == null) return new User();

                var originalPassword = trackedUser.UserPassword;
                var originalStateCodesCsv = trackedUser.StateCodesCsv;

                _db.Entry(trackedUser).CurrentValues.SetValues(model);

                bool passwordChanged = !string.IsNullOrWhiteSpace(model.UserPassword);
                if (passwordChanged)
                {
                    trackedUser.UserPassword = _passwordHasher.HashPassword(trackedUser, model.UserPassword);
                }
                else
                {
                    trackedUser.UserPassword = originalPassword;
                }

                var newStateCodesCsv = string.Join(",", model.StateCodes);
                trackedUser.StateCodesCsv = newStateCodesCsv;

                trackedUser.ModifiedDate = DateTime.Now;
                trackedUser.ModifiedBy = await _currentUserService.GetUsernameAsync();

                var entry = _db.Entry(trackedUser);
                var changes = new StringBuilder();

                foreach (var prop in entry.Properties)
                {
                    if (prop.IsModified)
                    {
                        string oldValue = prop.OriginalValue?.ToString() ?? "null";
                        string newValue = prop.CurrentValue?.ToString() ?? "null";

                        if (oldValue != newValue)
                        {
                            changes.AppendLine($"{prop.Metadata.Name}: '{oldValue}' → '{newValue}'");
                        }
                    }
                }

                if (passwordChanged)
                {
                    changes.AppendLine("UserPassword: '[PROTECTED]' → '[PROTECTED]'");
                }

                if (originalStateCodesCsv != newStateCodesCsv)
                {
                    changes.AppendLine($"StateCodesCsv: '{originalStateCodesCsv}' → '{newStateCodesCsv}'");
                }

                if (changes.Length == 0)
                {
                    return trackedUser;
                }

                await _loggingService.LogUserAction(
                    UserName: trackedUser.ModifiedBy,
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "User Master",
                    action: "User updated",
                    additionalInfo: changes.ToString()
                );

                return trackedUser;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"An error occurred in {nameof(UpdateFromRegisterModelAsync)}.");
                return new User();
            }
        }



        public async Task UpdateLevelAuthorizationAsync(int userId, bool isEnabled)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user is not null)
            {
                user.LevelAuthorization = isEnabled;
                _db.Users.Update(user);
            }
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
