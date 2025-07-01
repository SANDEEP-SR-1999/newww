using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.GeneralRepository
{
    public class ContactPersonRepository : Repository<ContactPerson>, IContactPersonRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ContactPersonRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<bool> ExistsByNameAsync(string contactPersonName, int? excludeId = null)
        {
            return await _db.ContactPerson
                .AnyAsync(c => c.ContactPersonName == contactPersonName && (!excludeId.HasValue || c.CustId != excludeId.Value));
        }

        public override async Task<ContactPerson> UpdateAsync(ContactPerson obj)
        {
            try
            {
                var existing = await _db.ContactPerson
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CustId == obj.CustId);

                if (existing == null)
                    return new ContactPerson();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.CustId), existing.CustId, obj.CustId);
                LogIfChanged(nameof(existing.ContactPersonName), existing.ContactPersonName, obj.ContactPersonName);
                LogIfChanged(nameof(existing.PhoneNo), existing.PhoneNo, obj.PhoneNo);
                LogIfChanged(nameof(existing.Email), existing.Email, obj.Email);
                LogIfChanged(nameof(existing.Designation), existing.Designation, obj.Designation);
                LogIfChanged(nameof(existing.Category), existing.Category, obj.Category);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.ContactPerson
                    .FirstOrDefaultAsync(c => c.CustId == obj.CustId);

                if (tracked != null)
                {
                    tracked.CustId = obj.CustId;
                    tracked.ContactPersonName = obj.ContactPersonName;
                    tracked.PhoneNo = obj.PhoneNo;
                    tracked.Email = obj.Email;
                    tracked.Designation = obj.Designation;
                    tracked.Category = obj.Category;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Contact Person Master",
                        action: "Contact Person data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ContactPersonRepository.UpdateAsync");
                return new ContactPerson();
            }
        }
    }
}
