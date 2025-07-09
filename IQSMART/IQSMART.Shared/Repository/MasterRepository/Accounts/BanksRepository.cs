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
    public class BanksRepository : Repository<Banks>, IBanksRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public BanksRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<Banks> UpdateAsync(Banks obj)
        {
            try
            {
                var existing = await _db.Bank
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.BankId == obj.BankId);

                if (existing == null)
                    return new Banks();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.BankId), existing.BankId, obj.BankId);
                LogIfChanged(nameof(existing.BankName), existing.BankName, obj.BankName);
                LogIfChanged(nameof(existing.AccountNo), existing.AccountNo, obj.AccountNo);
                LogIfChanged(nameof(existing.IFSCCode), existing.IFSCCode, obj.IFSCCode);
                LogIfChanged(nameof(existing.BankAddress), existing.BankAddress, obj.BankAddress);
                LogIfChanged(nameof(existing.BranchName), existing.BranchName, obj.BranchName);
                LogIfChanged(nameof(existing.BankState), existing.BankState, obj.BankState);
                LogIfChanged(nameof(existing.BankOPBal), existing.BankOPBal, obj.BankOPBal);
                LogIfChanged(nameof(existing.CreditLimit), existing.CreditLimit, obj.CreditLimit);


                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.Bank.FirstOrDefaultAsync(c => c.BankId == obj.BankId);
                if (tracked != null)
                {
                    tracked.BankId = obj.BankId;
                    tracked.BankName = obj.BankName;
                    tracked.AccountNo = obj.AccountNo;
                    tracked.BankAddress = obj.BankAddress;
                    tracked.IFSCCode = obj.IFSCCode;
                    tracked.BranchName = obj.BranchName;
                    tracked.BankState = obj.BankState;
                    tracked.BankOPBal = obj.BankOPBal;
                    tracked.CreditLimit = obj.CreditLimit;
                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Bank Master",
                        action: "Bank updated",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in BankRepository.UpdateAsync");
                return new Banks();
            }
        }
    }
}
