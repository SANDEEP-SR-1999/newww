using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccountsRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ExpenseRepository
{
    public class ExpenseRepository : Repository<Expense>, IExpenseRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ExpenseRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<Expense> UpdateAsync(Expense obj)
        {
            try
            {
                var existing = await _db.Expense
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.ExpenseCode == obj.ExpenseCode);

                if (existing == null)
                    return new Expense();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.ExpenseCode), existing.ExpenseCode, obj.ExpenseCode);
                LogIfChanged(nameof(existing.ExpenseName), existing.ExpenseName, obj.ExpenseName);
                LogIfChanged(nameof(existing.ExpenseDesc), existing.ExpenseDesc, obj.ExpenseDesc);
                LogIfChanged(nameof(existing.IsDirect), existing.IsDirect, obj.IsDirect);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.Expense.FirstOrDefaultAsync(c => c.ExpenseCode == obj.ExpenseCode);
                if (tracked != null)
                {
                    tracked.ExpenseCode = obj.ExpenseCode;
                    tracked.ExpenseName = obj.ExpenseName;
                    tracked.ExpenseDesc = obj.ExpenseDesc;
                    tracked.IsDirect = obj.IsDirect;
                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Expense Master",
                        action: "Expense updated",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ExpenseRepository.UpdateAsync");
                return new Expense();
            }
        }
    }
}
