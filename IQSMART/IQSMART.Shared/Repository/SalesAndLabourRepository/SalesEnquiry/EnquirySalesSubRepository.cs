using IQSMART.Shared.Data;
using IQSMART.Shared.Data.SalesAndLabour.SalesEnquiry;
using IQSMART.Shared.Repository.IRepository.ISalesAndLabourRepository.ISalesEnquiry;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.SalesAndLabourRepository.SalesEnquiry
{
    public class EnquirySalesSubRepository : Repository<EnquirySalesSub>, IEnquirySalesSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public EnquirySalesSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService
        ) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<EnquirySalesSub> UpdateAsync(EnquirySalesSub obj)
        {
            try
            {
                var tracked = await _db.EnquirySalesSub
                    .FirstOrDefaultAsync(c => c.EnquirySubId == obj.EnquirySubId);

                if (tracked == null)
                    return new EnquirySalesSub(); // Or throw exception if preferred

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

                if (changes.Length > 0)
                {
                    // Log changes
                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Enquiry SalesSub Master",
                        action: "Enquiry SalesSub data modified",
                        additionalInfo: changes.ToString()
                    );

                    await _db.SaveChangesAsync(); // persist changes
                }

                return tracked;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(
                    ex, $"Error in {nameof(UpdateAsync)} (EnquirySalesSub)"
                );
                return new EnquirySalesSub();
            }
        }

        public async Task RemoveEnquirySubItemAsync(int itemId, int enquiryId, int enquirySubId, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _db.EnquirySalesSub
                    .FirstOrDefaultAsync(c =>
                        c.EnquiryId == enquiryId &&
                        c.ItemId == itemId &&
                        c.EnquirySubId == enquirySubId,
                        cancellationToken);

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
