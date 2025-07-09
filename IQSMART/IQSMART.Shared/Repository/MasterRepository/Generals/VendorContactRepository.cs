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
    public class VendorContactRepository : Repository<VendorContact>, IVendorContactRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;
        public VendorContactRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }
        public async Task<bool> ExistsByNameAsync(string ContactPerson, int? excludeId = null)
        {
            return await _db.VendorContact.AnyAsync(c => c.ContactPerson == ContactPerson && (!excludeId.HasValue || c.Id != excludeId.Value));
        }
        public override async Task<VendorContact> UpdateAsync(VendorContact obj)
        {
            try
            {

                var existing = await _db.VendorContact
                    .Include(c => c.ContactPerson)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.VendorCode == obj.VendorCode);

                if (existing == null)
                    return new VendorContact();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }
                LogIfChanged(nameof(existing.ContactPerson), existing.ContactPerson, obj.ContactPerson);
                LogIfChanged(nameof(existing.ContactNo), existing.ContactNo, obj.ContactNo);
                LogIfChanged(nameof(existing.Email), existing.Email, obj.Email);
                LogIfChanged(nameof(existing.Designation), existing.Designation, obj.Designation);
                LogIfChanged(nameof(existing.Category), existing.Category, obj.Category);
                LogIfChanged(nameof(existing.VendorCode), existing.VendorCode, obj.VendorCode);
                if (changes.Length == 0)
                    return existing;
                var tracked = await _db.VendorContact.FirstOrDefaultAsync(c => c.Id == obj.Id);
                if (tracked == null)
                {
                    tracked.ContactPerson = obj.ContactPerson;
                    tracked.ContactNo = obj.ContactNo;
                    tracked.Email = obj.Email;
                    tracked.Designation = obj.Designation;
                    tracked.Category = obj.Category;
                    tracked.VendorCode = obj.VendorCode;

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

                await _loggingService.LogDeveloperError(ex, "Error in VendorContactRepository.UpdateAsync");
                return new VendorContact();
            }
        }
    }
}
