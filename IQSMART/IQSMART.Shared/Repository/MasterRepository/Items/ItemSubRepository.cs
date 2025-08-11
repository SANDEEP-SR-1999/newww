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
        ) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public override async Task<ItemSub> UpdateAsync(ItemSub obj)
        {
            try
            {
                var tracked = await _db.ItemSub
                    .Include(x => x.Vendor)
                    .Include(x => x.Customer)
                    .FirstOrDefaultAsync(c => c.Id == obj.Id);

                if (tracked == null)
                    return new ItemSub();

                // Clone original values for comparison
                var originalValues = _db.Entry(tracked).OriginalValues.Clone();
                var changes = new StringBuilder();

                // Get original navigation values
                var oldVendorName = tracked.Vendor?.VendorName ?? "N/A";
                var oldCustomerName = tracked.Customer?.CustName ?? "N/A";

                // Apply new values
                _db.Entry(tracked).CurrentValues.SetValues(obj);

                // Get updated navigation values
                var newVendor = await _db.Vendor.FirstOrDefaultAsync(v => v.VendorCode == obj.VendorId);
                var newCustomer = await _db.Customer.FirstOrDefaultAsync(c => c.CustId == obj.CustomerId);
                var newVendorName = newVendor?.VendorName ?? "N/A";
                var newCustomerName = newCustomer?.CustName ?? "N/A";

                // Compare and log changes in primitive fields
                foreach (var prop in _db.Entry(tracked).Properties)
                {
                    var oldVal = originalValues[prop.Metadata.Name]?.ToString() ?? "null";
                    var newVal = prop.CurrentValue?.ToString() ?? "null";
                    if (oldVal != newVal)
                    {
                        changes.AppendLine($"{prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                    }
                }

                // Compare and log changes in navigation properties
                if (oldVendorName != newVendorName)
                    changes.AppendLine($"VendorName: '{oldVendorName}' → '{newVendorName}'");

                if (oldCustomerName != newCustomerName)
                    changes.AppendLine($"CustomerName: '{oldCustomerName}' → '{newCustomerName}'");

                if (changes.Length == 0)
                    return tracked; // No changes to save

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
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemSubRepository.UpdateAsync");
                return new ItemSub();
            }
        }


    }
}
