using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Data.Master.Admin_Module;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdmins;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.Admins
{
    public class UserAuthorityRepository : Repository<UserAuthority>, IUserAuthorityRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public UserAuthorityRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<UserAuthority>> GetAllWithUserAsync()
        {
            return await _db.UserAuthority
                .Include(ua => ua.User) // Assuming navigation property to User exists
                .Select(ua => new UserAuthority
                {
                   // UserName = ua.User.UserName,
                    IsPR = ua.IsPR,
                    IsPRLevel = ua.IsPRLevel,
                    IsPO = ua.IsPO,
                    IsPOLevel = ua.IsPOLevel,
                    IsRc = ua.IsRc,
                    IsRcLevel = ua.IsRcLevel,
                    IsLeave = ua.IsLeave,
                    IsLeaveLevel = ua.IsLeaveLevel
                })
                .ToListAsync();
        }

        public override async Task<UserAuthority> UpdateAsync(UserAuthority obj)
        {
            try
            {
                var existing = await _db.UserAuthority
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == obj.Id);

                if (existing == null)
                    return new UserAuthority();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.IsPO), existing.IsPO, obj.IsPO);
                LogIfChanged(nameof(existing.IsPOLevel), existing.IsPOLevel, obj.IsPOLevel);
                LogIfChanged(nameof(existing.IsPR), existing.IsPR, obj.IsPR);
                LogIfChanged(nameof(existing.IsPRLevel), existing.IsPRLevel, obj.IsPRLevel);
                LogIfChanged(nameof(existing.IsRc), existing.IsRc, obj.IsRc);
                LogIfChanged(nameof(existing.IsRcLevel), existing.IsRcLevel, obj.IsRcLevel);
                LogIfChanged(nameof(existing.IsLeave), existing.IsLeave, obj.IsLeave);
                LogIfChanged(nameof(existing.IsLeaveLevel), existing.IsLeaveLevel, obj.IsLeaveLevel);


                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.UserAuthority
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (tracked == null)
                    return new UserAuthority();

                _db.Entry(tracked).CurrentValues.SetValues(obj);
                tracked.ModifiedDate = DateTime.Now;
                tracked.ModifiedBy = await _currentUserService.GetUsernameAsync();

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "User Level Authorization",
                    action: "User level authorization updated",
                    additionalInfo: changes.ToString()
                );

                return tracked;

            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in {nameof(UpdateAsync)} (UserAuthority)");
                return new UserAuthority();
            }
        }
    }
}
