using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour_Module.SalesQuotation;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.IMfgQuotation;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.MfgQuotation
{
    public class MfgQuoteRepository : Repository<MfgQuote>, IMfgQuoteRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public MfgQuoteRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<MfgQuote> UpdateAsync(MfgQuote obj)
        {
            try
            {
                // Load parent with children
                var tracked = await _db.MfgQuote
                    .Include(q => q.MfgQuoteSub)
                    .FirstOrDefaultAsync(c => c.QuoteId == obj.QuoteId);

                if (tracked == null)
                    return new MfgQuote();

                var changes = new StringBuilder();

                // Track parent changes
                var entry = _db.Entry(tracked);
                var originalValues = entry.OriginalValues.Clone();
                entry.CurrentValues.SetValues(obj);

                foreach (var prop in entry.Properties)
                {
                    if (prop.IsModified)
                    {
                        var oldVal = originalValues[prop.Metadata.Name]?.ToString() ?? "null";
                        var newVal = prop.CurrentValue?.ToString() ?? "null";

                        if (oldVal != newVal)
                            changes.AppendLine($"Parent - {prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                    }
                }

                // Track child changes
                foreach (var sub in tracked.MfgQuoteSub)
                {
                    var subObj = obj.MfgQuoteSub.FirstOrDefault(x => x.QuoteSubId == sub.QuoteSubId);
                    if (subObj != null)
                    {
                        var subEntry = _db.Entry(sub);
                        var subOriginalValues = subEntry.OriginalValues.Clone();
                        subEntry.CurrentValues.SetValues(subObj);

                        foreach (var prop in subEntry.Properties)
                        {
                            if (prop.IsModified)
                            {
                                var oldVal = subOriginalValues[prop.Metadata.Name]?.ToString() ?? "null";
                                var newVal = prop.CurrentValue?.ToString() ?? "null";

                                if (oldVal != newVal)
                                    changes.AppendLine($"Child {sub.QuoteSubId} - {prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                            }
                        }
                    }
                }

                // If no changes, return
                if (changes.Length == 0)
                    return tracked;

                // Log user action
                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Manufacturing Quote",
                    action: "Manufacturing Quote data modified",
                    additionalInfo: changes.ToString()
                );

                // Save changes
                await _db.SaveChangesAsync();

                return tracked;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in {nameof(UpdateAsync)} (Manufacturing Quotation)");
                return new MfgQuote();
            }
        }

        public async Task<string> GetLastQuoteNoAsync(string suffix)
        {
            var lastNumberStr = await _db.MfgQuote
                .FromSqlRaw(@"
                SELECT TOP 1 * 
                FROM MfgQuote WITH (UPDLOCK, ROWLOCK) 
                WHERE Suffix = {0} 
                ORDER BY TRY_CAST(QuoteNo AS INT) DESC", suffix)
                .Select(q => q.QuoteNo)
                .FirstOrDefaultAsync();

            return lastNumberStr ?? "0";
        }


        public async Task<IEnumerable<MfgQuote>> GetAllWithItemsAsync()
        {
            return await _db.MfgQuote
                        .Include(q => q.Customer)
                        .Include(q => q.Currency)
                        .Include(q => q.MfgQuoteSub)
                        .ToListAsync();
        }

    }
    
}
