using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.General_Module;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGenerals;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.Generals
{
    public class VendorInDirectRepository : Repository<VendorInDirect>, IVendorInDirectRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public VendorInDirectRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
        public async Task<bool> ExistsByNameAsync(string AltVendorName, int? excludeId = null)
        {
            return await _db.VendorInDirect.AnyAsync(c => c.AltVendorName == AltVendorName && (!excludeId.HasValue || c.AltVendorCode != excludeId.Value));
        }

        public override async Task<VendorInDirect> UpdateAsync(VendorInDirect obj)
        {
            try
            {
                var existing = await _db.VendorInDirect
                    .Include(c => c.AltVendorName)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.AltVendorCode == obj.AltVendorCode);

                if (existing == null)
                    return new VendorInDirect();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.AltVendorCode), existing.AltVendorCode, obj.AltVendorCode);
                LogIfChanged(nameof(existing.VendorCode), existing.VendorCode, obj.VendorCode);
                LogIfChanged("VendorName", existing.Vendor?.VendorName, obj.Vendor?.VendorName);
                LogIfChanged(nameof(existing.AltVendorName), existing.AltVendorName, obj.AltVendorName);
                LogIfChanged(nameof(existing.AltVendorAddr1), existing.AltVendorAddr1, obj.AltVendorAddr1);
                LogIfChanged(nameof(existing.AltVendorAddr2), existing.AltVendorAddr2, obj.AltVendorAddr2);
                LogIfChanged(nameof(existing.City), existing.City, obj.City);
                LogIfChanged(nameof(existing.Country), existing.Country, obj.Country);
                LogIfChanged(nameof(existing.Email), existing.Email, obj.Email);
                LogIfChanged(nameof(existing.GSTNo), existing.GSTNo, obj.GSTNo);
                LogIfChanged(nameof(existing.StateName), existing.StateName, obj.StateName);
                LogIfChanged(nameof(existing.PinCode), existing.PinCode, obj.PinCode);
                LogIfChanged(nameof(existing.PANNo), existing.PANNo, obj.PANNo);
                LogIfChanged(nameof(existing.ContactPerson), existing.ContactPerson, obj.ContactPerson);
                LogIfChanged(nameof(existing.ContactNo), existing.ContactNo, obj.ContactNo);

                if (changes.Length == 0)
                    return existing;
                var tracked = await _db.VendorInDirect.FirstOrDefaultAsync(c => c.AltVendorCode == obj.AltVendorCode);
                if (tracked == null)
                {
                    tracked.AltVendorName = obj.AltVendorName;
                    tracked.AltVendorAddr1 = obj.AltVendorAddr1;
                    tracked.AltVendorAddr2 = obj.AltVendorAddr2;
                    tracked.Email = obj.Email;
                    tracked.City = obj.City;
                    tracked.Country = obj.Country;
                    tracked.GSTNo = obj.GSTNo;
                    tracked.PANNo = obj.PANNo;
                    tracked.StateName = obj.StateName;
                    tracked.PinCode = obj.PinCode;
                    tracked.ContactNo = obj.ContactNo;
                    tracked.ContactPerson = obj.ContactPerson;


                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "VendorContact Master",
                        action: "VendorContact data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {

                await _loggingService.LogDeveloperError(ex, "Error in VendorInDirectRepository.UpdateAsync");
                return new VendorInDirect();
            }
        }
    }
}
