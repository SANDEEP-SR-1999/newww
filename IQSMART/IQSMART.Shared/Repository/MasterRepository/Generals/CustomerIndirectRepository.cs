using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.GeneralRepository
{
    public class CustomerIndirectRepository : Repository<CustomerIndirect>, ICustomerIndirectRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public CustomerIndirectRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<bool> ExistsByNameAsync(string AltCustName, int? excludeId = null)
        {
            return await _db.CustomerIndirect.AnyAsync(c => c.AltCustName == AltCustName && (!excludeId.HasValue || c.AltCustId != excludeId.Value));
        }

        public override async Task<CustomerIndirect> UpdateAsync(CustomerIndirect obj)
        {
            try
            {
                var existing = await _db.CustomerIndirect
                                         .AsNoTracking()
                                         .FirstOrDefaultAsync(c => c.AltCustId == obj.AltCustId);
                if (existing == null)
                    return new CustomerIndirect();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.CustId), existing.CustId, obj.CustId);
                LogIfChanged(nameof(existing.AltCustName), existing.AltCustName, obj.AltCustName);
                LogIfChanged(nameof(existing.AltCustAddr1), existing.AltCustAddr1, obj.AltCustAddr1);
                LogIfChanged(nameof(existing.AltCustAddr2), existing.AltCustAddr2, obj.AltCustAddr2);
                LogIfChanged(nameof(existing.City), existing.City, obj.City);
                LogIfChanged(nameof(existing.Country), existing.Country, obj.Country);
                LogIfChanged(nameof(existing.Email), existing.Email, obj.Email);
                LogIfChanged(nameof(existing.GSTNo), existing.GSTNo, obj.GSTNo);
                LogIfChanged(nameof(existing.State), existing.State, obj.State);
                LogIfChanged(nameof(existing.Pincode), existing.Pincode, obj.Pincode);
                LogIfChanged(nameof(existing.ContactPerson), existing.ContactPerson, obj.ContactPerson);
                LogIfChanged(nameof(existing.ContactNo), existing.ContactNo, obj.ContactNo);
                LogIfChanged(nameof(existing.PANNo), existing.PANNo, obj.PANNo);

                if (changes.Length == 0)
                    return existing;

                var tracked = await _db.CustomerIndirect.FirstOrDefaultAsync(c => c.AltCustId == obj.AltCustId);
                if (tracked != null)
                {
                    tracked.CustId = obj.CustId;
                    tracked.AltCustName = obj.AltCustName;
                    tracked.AltCustAddr1 = obj.AltCustAddr1;
                    tracked.AltCustAddr2 = obj.AltCustAddr2;
                    tracked.City = obj.City;
                    tracked.Country = obj.Country;
                    tracked.Email = obj.Email;
                    tracked.GSTNo = obj.GSTNo;
                    tracked.State = obj.State;
                    tracked.Pincode = obj.Pincode;
                    tracked.ContactPerson = obj.ContactPerson;
                    tracked.ContactNo = obj.ContactNo;
                    tracked.PANNo = obj.PANNo;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Customer Indirect Master",
                        action: "Customer Indirect data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in CustomerIndirectRepository.UpdateAsync");
                return new CustomerIndirect();
            }
        }
    }
}
