using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.Items
{
    public class ItemSubRepository : Repository<ItemSub>, IItemSubRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ItemSubRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService
        ) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<ItemSub> UpdateAsync(ItemSub obj)
        {
            try
            {
                // Load existing with related entities
                var existing = await _db.ItemSub
                    .AsNoTracking()
                    .Include(x => x.Vendor)
                    .Include(x => x.Customer)
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (existing == null)
                    return new ItemSub();

                var changes = new StringBuilder();

                // Helper for change logging
                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                // Get vendor/customer names for logging
                var oldVendorName = existing.Vendor?.VendorName ?? "N/A";
                var oldCustomerName = existing.Customer?.CustName ?? "N/A";

                var newVendor = await _db.Vendor.FirstOrDefaultAsync(v => v.VendorCode == obj.VendorId);
                var newCustomer = await _db.Customer.FirstOrDefaultAsync(c => c.CustId == obj.CustomerId);

                var newVendorName = newVendor?.VendorName ?? "N/A";
                var newCustomerName = newCustomer?.CustName ?? "N/A";

                // Log by name instead of ID
                LogIfChanged("VendorName", oldVendorName, newVendorName);
                LogIfChanged("CustomerName", oldCustomerName, newCustomerName);
                LogIfChanged(nameof(existing.ClassId), existing.ClassId, obj.ClassId);
                LogIfChanged(nameof(existing.Rate), existing.Rate, obj.Rate);

                if (changes.Length == 0)
                    return existing;

                // Now update the tracked entity
                var tracked = await _db.ItemSub.FirstOrDefaultAsync(c => c.Id == obj.Id);
                if (tracked != null)
                {
                    tracked.VendorId = obj.VendorId;
                    tracked.CustomerId = obj.CustomerId;
                    tracked.Rate = obj.Rate;
                    tracked.ClassId = obj.ClassId;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Item Assign To",
                        action: "Item Assign data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemSubRepository.UpdateAsync");
                return new ItemSub();
            }
        }

    }
}
