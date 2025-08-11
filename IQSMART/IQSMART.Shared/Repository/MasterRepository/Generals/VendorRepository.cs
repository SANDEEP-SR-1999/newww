using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.GeneralRepository
{
    public class VendorRepository : Repository<Vendor>, IVendorRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public VendorRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<bool> ExistsByNameAsync(string vendorName, int? excludeId = null)
        {
            return await _db.Vendor.AnyAsync(v => v.VendorName == vendorName && (!excludeId.HasValue || v.VendorCode != excludeId.Value));
        }

        public override async Task<Vendor> UpdateAsync(Vendor obj)
        {
            try
            {
                var tracked = await _db.Vendor.FirstOrDefaultAsync(v => v.VendorCode == obj.VendorCode);
                if (tracked == null)
                    return new Vendor();

                var entry = _db.Entry(tracked);
                var originalValues = entry.OriginalValues.Clone();

                // Update modified date/user if needed
                tracked.ModifiedBy = await _currentUserService.GetUsernameAsync();
                tracked.ModifiedDate = DateTime.Now;

                // Apply new values
                entry.CurrentValues.SetValues(obj);

                var changes = new StringBuilder();

                foreach (var prop in entry.Properties)
                {
                    if (prop.IsModified)
                    {
                        var oldVal = originalValues[prop.Metadata.Name]?.ToString() ?? "null";
                        var newVal = prop.CurrentValue?.ToString() ?? "null";

                        if (oldVal != newVal)
                            changes.AppendLine($"{prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                    }
                }

                if (changes.Length > 0)
                {
                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: tracked.ModifiedBy,
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Vendor Master",
                        action: "Vendor data modified",
                        additionalInfo: changes.ToString()
                    );
                }

                return tracked;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "An error occurred while handling the Vendor UpdateAsync() method.");
                return new Vendor();
            }
        }


    }
}
