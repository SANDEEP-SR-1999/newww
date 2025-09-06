using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesEnquiry;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.SalesEnquiry
{
    public class EnquirySalesSubRepository : Repository<EnquirySalesSub>, IEnquirySalesSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public EnquirySalesSubRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
        public override async Task<EnquirySalesSub> UpdateAsync(EnquirySalesSub obj)
        {
            try
            {
                var tracked = await _db.EnquirySalesSub.FirstOrDefaultAsync(c => c.EnquiryId == obj.EnquiryId);
                if (tracked == null)
                    return new EnquirySalesSub();

                var entry = _db.Entry(tracked);
                var originalValues = entry.OriginalValues.Clone();

                // Apply updated values
                _db.Entry(tracked).CurrentValues.SetValues(obj);


                // Detect changes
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
                    return tracked; // No actual changes


                // Log the update
                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Enquiry Sales Sub",
                    action: "EnquirySalesSub modified",
                    additionalInfo: changes.ToString()
                );

                return tracked;

            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, "Error in EnquirySalesSubRepository.UpdateAsync");
                return new EnquirySalesSub();
            }
        }
        public async Task RemoveEnquirySubItemAsync(int itemId, int enquiryId, int EnquirySubId, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _db.EnquirySalesSub
                    .FirstOrDefaultAsync(c => c.EnquiryId == enquiryId && c.ItemId == itemId && c.EnquirySubId == EnquirySubId, cancellationToken);

                if (item != null)
                {
                    _db.EnquirySalesSub.Remove(item);
                    await _db.SaveChangesAsync(cancellationToken);
                }
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in EnquirySalesSubRepository.RemoveEnquirySubItemAsync");
            }
        }
    }
}
