using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Data.Master.Accounts_Module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccounts;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.Accounts
{

    public class IncomeRepository : Repository<Income>, IIncomeRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public IncomeRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
        public override async Task<Income> UpdateAsync(Income obj)
        {

            try
            {
                var existing = await _db.Income
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.IncomeCode == obj.IncomeCode);

                if (existing == null)
                    return new Income();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.IncomeCode), existing.IncomeCode, obj.IncomeCode);
                LogIfChanged(nameof(existing.IncomeName), existing.IncomeName, obj.IncomeName);
                LogIfChanged(nameof(existing.IncomeDesc), existing.IncomeDesc, obj.IncomeDesc);
                LogIfChanged(nameof(existing.IsDirect), existing.IsDirect, obj.IsDirect);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.Income.FirstOrDefaultAsync(c => c.IncomeCode == obj.IncomeCode);
                if (tracked != null)
                {
                    tracked.IncomeCode = obj.IncomeCode;
                    tracked.IncomeName = obj.IncomeName;
                    tracked.IncomeDesc = obj.IncomeDesc;
                    tracked.IsDirect = obj.IsDirect;
                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Income Master",
                        action: "income updated",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in IncomeRepository.UpdateAsync");
                return new Income();
            }

        }

    }
}
