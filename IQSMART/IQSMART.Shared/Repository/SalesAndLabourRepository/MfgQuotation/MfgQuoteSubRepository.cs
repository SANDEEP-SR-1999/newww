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

    public class MfgQuoteSubRepository: Repository<MfgQuoteSub>, IMfgQuoteSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public MfgQuoteSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }


        public override async Task<MfgQuoteSub> UpdateAsync(MfgQuoteSub obj)
        {
            try
            {
                var tracked = await _db.MfgQuoteSub
                    .FirstOrDefaultAsync(c => c.QuoteSubId == obj.QuoteSubId);

                if (tracked == null)
                    return new MfgQuoteSub(); // Or throw exception if preferred

                var entry = _db.Entry(tracked);
                var originalValues = entry.OriginalValues
                    .Properties
                    .ToDictionary(p => p.Name, p => entry.OriginalValues[p]?.ToString() ?? "null");

                // Apply new values
                entry.CurrentValues.SetValues(obj);

                var changes = new StringBuilder();
                foreach (var prop in entry.Properties)
                {
                    if (prop.IsModified)
                    {
                        var oldVal = originalValues[prop.Metadata.Name];
                        var newVal = prop.CurrentValue?.ToString() ?? "null";

                        if (oldVal != newVal)
                            changes.AppendLine($"{prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                    }
                }

                if (changes.Length == 0)
                    return tracked; // No changes detected

                // Save to DB
                await _db.SaveChangesAsync();

                // Log changes
                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Manufacturing QuoteSub Master",
                    action: "Manufacturing QuoteSub data modified",
                    additionalInfo: changes.ToString()
                );

                return tracked;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex, $"Error in {nameof(UpdateAsync)} (Manufacturing Quote-Sub)"
                );
                return new MfgQuoteSub();
            }
        }

    }
   
}
