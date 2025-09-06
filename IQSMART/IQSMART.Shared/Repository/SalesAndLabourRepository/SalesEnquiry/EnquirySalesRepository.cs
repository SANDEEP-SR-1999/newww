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
    public class EnquirySalesRepository : Repository<EnquirySales>, IEnquirySalesRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;



        public EnquirySalesRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
        public override async Task<EnquirySales> UpdateAsync(EnquirySales obj)
        {
            try
            {
                var tracked = await _db.EnquirySales.FirstOrDefaultAsync(c => c.EnquiryId == obj.EnquiryId);
                if (tracked == null)
                    return new EnquirySales();

                var entry = _db.Entry(tracked);
                var originalValues = entry.OriginalValues.Clone();

                // Apply updated values
                _db.Entry(tracked).CurrentValues.SetValues(obj);
                tracked.ModifiedBy = await _currentUserService.GetUsernameAsync();
                tracked.ModifiedDate = DateTime.Now;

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
                    UserName: tracked.ModifiedBy,
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Enquiry Sales",
                    action: "Enquiry Sales modified",
                    additionalInfo: changes.ToString()
                );

                return tracked;
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, "Error in EnquirySalesRepository.UpdateAsync");
                return new EnquirySales();
            }
        }
        public async Task<bool> CancelEnquirySalesAsync(int EnquiryId)
        {
            try
            {
                // simple update query
                var enquiry = await _db.EnquirySales.FindAsync(EnquiryId);
                if (enquiry != null)
                {
                    enquiry.Cancel = true;
                    enquiry.CancelDate = DateTime.Now;

                    await _db.SaveChangesAsync();
                }


                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "EnquirySales",
                    action: "EnquirySales Cancelled",
                    additionalInfo: $"EnquiryId:{EnquiryId}"
                );
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in EnquirySalesSubRepository.CancelEnquirySalesAsync");
                return false;
            }
        }

        public async Task<bool> RevertEnquirySalesAsync(int EnquiryId)
        {
            try
            {
                var enquiry = await _db.EnquirySales.FindAsync(EnquiryId);
                if (enquiry != null)
                {
                    enquiry.Cancel = false;
                    enquiry.CancelDate = DateTime.Now;

                    await _db.SaveChangesAsync();
                }



                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "EnquirySales",
                    action: "EnquirySales Revert",
                    additionalInfo: $"EnquiryId:{EnquiryId}"
                );
                return true;
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, "Error in EnquirySalesSubRepository.RevertEnquirySalesAsync");
                return false;
            }
        }

        public async Task<List<EnquirySales>> to_Get_Customer_EnquiryList()
        {
            try
            {
                var enquiries = await _db.EnquirySales
                                    .Include(e => e.Customer)
                                    .Include(e => e.EnquirySalesSubs.Where(s => !s.Item.Hide)) // Item.Hide is a bool
                                        .ThenInclude(s => s.Item)
                                    .OrderByDescending(e => e.CreatedDate)
                                    .ToListAsync();
                return enquiries;

            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, "Error in EnquirySalesSubRepository.to_Get_Customer_EnquiryList");
                return null;
            }

        }
        public int Check_Attachment_Item(int itemId)
        {
            try
            {

                var correspondences = _db.Correspondences
                                         .Where(c => c.ReferenceId == itemId && c.ReferenceType == "Item")
                                         .ToList();

                var items = _db.Item
                               .Where(i => i.ItemId == itemId)
                               .ToList();

                var corrWithItem = (from c in correspondences
                                    join i in items on c.ReferenceId equals i.ItemId
                                    select c)
                                   .ToList();

                return corrWithItem.Count;
            }
            catch (Exception ex)
            {

                _loggingService.LogDeveloperError(ex, "Error in EnquirySalesSubRepository.Check_Attachment_Item");
                return 0;
            }

        }

    }

}
