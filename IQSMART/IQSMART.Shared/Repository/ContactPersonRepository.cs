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
    public class ContactPersonRepository : Repository<ContactPerson>, IContactPersonRepository
    {
        private readonly ApplicationDbContext _db;

        public ContactPersonRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public async Task<bool> ExistsByNameAsync(string ContactPersonName, int? excludeId = null)
        {
            return await _db.ContactPerson.AnyAsync(c => c.ContactPersonName == ContactPersonName && (!excludeId.HasValue || c.CustId != excludeId.Value));
        }
        public override async Task<ContactPerson> UpdateAsync(ContactPerson obj)
        {
            var existing = await _db.ContactPerson.FirstOrDefaultAsync(c => c.CustId == obj.CustId);
            if (existing != null)
            {
                existing.CustId = obj.CustId;
                existing.ContactPersonName = obj.ContactPersonName;
                existing.PhoneNo = obj.PhoneNo;
                existing.Email = obj.Email;
                existing.Designation = obj.Designation;
                existing.Category = obj.Category;
                return existing;
            }

            return new ContactPerson();
        }
    }

}
