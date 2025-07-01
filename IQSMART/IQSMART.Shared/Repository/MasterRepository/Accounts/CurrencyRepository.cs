using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Accounts;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccountsRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ExpenseRepository
{
    public class CurrencyRepository : Repository<Currency>, ICurrencyRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public CurrencyRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<Currency> UpdateAsync(Currency obj)
        {
            try
            {
                var existing = await _db.Currency
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CurrId == obj.CurrId);

                if (existing == null)
                    return new Currency();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.CurrName), existing.CurrName, obj.CurrName);
                LogIfChanged(nameof(existing.CurrSub), existing.CurrSub, obj.CurrSub);
                LogIfChanged(nameof(existing.Symbol), existing.Symbol, obj.Symbol);

                if (changes.Length == 0)
                    return existing; // no change detected

                var tracked = await _db.Currency.FirstOrDefaultAsync(c => c.CurrId == obj.CurrId);
                if (tracked != null)
                {
                    tracked.CurrName = obj.CurrName;
                    tracked.CurrSub = obj.CurrSub;
                    tracked.Symbol = obj.Symbol;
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
                return new Currency();
            }
        }
    }
}
