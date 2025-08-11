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
            : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<UserAuthority>> GetAllWithUserAsync()
        {
            return await _db.UserAuthority
                //.Include(ua => ua.User)
                //.Where(ua => ua.User != null && ua.User.LevelAuthorization == true)
                .ToListAsync();
        }


        public override async Task<UserAuthority> UpdateAsync(UserAuthority obj)
        {
            try
            {
                var tracked = await _db.UserAuthority.FirstOrDefaultAsync(c => c.Id == obj.Id);
                if (tracked == null)
                    return new UserAuthority();

                var entry = _db.Entry(tracked);
                var originalValues = entry.OriginalValues.Clone();

                _db.Entry(tracked).CurrentValues.SetValues(obj);

                tracked.ModifiedDate = DateTime.Now;
                tracked.ModifiedBy = await _currentUserService.GetUsernameAsync();

                var changes = new StringBuilder();
                foreach (var prop in entry.Properties)
                {
                    if (prop.IsModified)
                    {
                        var oldValue = originalValues[prop.Metadata.Name]?.ToString() ?? "null";
                        var newValue = prop.CurrentValue?.ToString() ?? "null";

                        if (oldValue != newValue)
                        {
                            changes.AppendLine($"{prop.Metadata.Name}: '{oldValue}' → '{newValue}'");
                        }
                    }
                }

                if (changes.Length == 0)
                    return tracked;

                await _loggingService.LogUserAction(
                    UserName: tracked.ModifiedBy,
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
