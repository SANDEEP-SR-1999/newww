using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccounts;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.Accounts
{
    public class CurrencyTodayRepository : Repository<CurrencyToday>, ICurrencyTodayRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public CurrencyTodayRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<CurrencyToday> UpdateAsync(CurrencyToday obj)
        {
            try
            {
                var existing = await _db.CurrencyToday
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (existing == null)
                    return new CurrencyToday();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.CurrId), existing.CurrId, obj.CurrId);
                LogIfChanged(nameof(existing.CurrValueInRs), existing.CurrValueInRs, obj.CurrValueInRs);

                if (changes.Length == 0)
                    return existing; // no change detected

                var tracked = await _db.CurrencyToday.FirstOrDefaultAsync(c => c.Id == obj.Id);
                if (tracked != null)
                {
                    tracked.Id = obj.Id;
                    tracked.CurrId = obj.CurrId;
                    tracked.CurrValueInRs = obj.CurrValueInRs;
                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Currency Master",
                        action: "Currency data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in CurrencyRepository.UpdateAsync");
                return new CurrencyToday();
            }

        }
    }
}
