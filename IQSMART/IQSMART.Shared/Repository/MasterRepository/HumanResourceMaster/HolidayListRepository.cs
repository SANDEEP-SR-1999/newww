using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Company_Module;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResource_Master;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.HumanResourceMaster
{
    public class HolidayListRepository : Repository<HolidayList>, IHolidayListRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public HolidayListRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }


        public override async Task<HolidayList> UpdateAsync(HolidayList obj)
        {
            try
            {
                var existing = await _db.HolidayList
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (existing == null)
                    return new HolidayList();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                // Log all relevant field changes
                LogIfChanged(nameof(existing.HolidayName), existing.HolidayName, obj.HolidayName);
                LogIfChanged(nameof(existing.HolidayDate), existing.HolidayDate, obj.HolidayDate);
                LogIfChanged(nameof(existing.HolidayDay), existing.HolidayDay, obj.HolidayDay);
                LogIfChanged(nameof(existing.Description), existing.Description, obj.Description);
                LogIfChanged(nameof(existing.CreatedBy), existing.CreatedBy, obj.CreatedBy);
                LogIfChanged(nameof(existing.CreatedDate), existing.CreatedDate, obj.CreatedDate);
                LogIfChanged(nameof(existing.ModifiedBy), existing.ModifiedBy, obj.ModifiedBy);
                LogIfChanged(nameof(existing.ModifiedDate), existing.ModifiedDate, obj.ModifiedDate);
               

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.HolidayList
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (tracked == null)
                    return new HolidayList();

                _db.Entry(tracked).CurrentValues.SetValues(obj);
                tracked.ModifiedDate = DateTime.UtcNow;
                tracked.ModifiedBy = await _currentUserService.GetUsernameAsync();

                await _loggingService.LogUserAction(
                    UserName: tracked.ModifiedBy,
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Holiday List",
                    action: "Holiday List modified",
                    additionalInfo: changes.ToString()
                );

                return tracked;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in HolidayList.UpdateAsync");
                return new HolidayList();
            }
        }
    }
}
