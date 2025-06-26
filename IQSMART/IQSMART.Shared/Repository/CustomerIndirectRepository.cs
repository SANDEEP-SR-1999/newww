using IQSMART.Shared.Data;
using IQSMART.Shared.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository
{
    public class CustomerIndirectRepository : Repository<CustomerIndirect>, ICustomerIndirectRepository
    {
        private readonly ApplicationDbContext _db;

        public CustomerIndirectRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public async Task<bool> ExistsByNameAsync(string AltCustName, int? excludeId = null)
        {
            return await _db.CustomerIndirect.AnyAsync(c => c.AltCustName == AltCustName && (!excludeId.HasValue || c.AltCustId != excludeId.Value));
        }
        public override async Task<CustomerIndirect> UpdateAsync(CustomerIndirect obj)
        {
            var existing = await _db.CustomerIndirect.FirstOrDefaultAsync(c => c.AltCustId == obj.AltCustId);
            if (existing != null)
            {
                existing.CustId = obj.CustId;
                existing.AltCustName = obj.AltCustName;
                existing.AltCustAddr1 = obj.AltCustAddr1;
                existing.AltCustAddr2 = obj.AltCustAddr2;
                existing.City = obj.City;
                existing.Country = obj.Country;
                existing.Email = obj.Email;
                existing.GSTNo = obj.GSTNo;
                existing.State = obj.State;
                existing.Pincode = obj.Pincode;
                existing.ContactPerson = obj.ContactPerson;
                existing.ContactNo = obj.ContactNo;
                existing.PANNo = obj.PANNo;


                return existing;
            }

            return new CustomerIndirect();
        }
    }
}
