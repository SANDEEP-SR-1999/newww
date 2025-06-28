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
    public class ItemProductAssignRepository : Repository<ItemProductAssign>, IItemProductAssignRepository
    {
        private readonly ApplicationDbContext _db;
        public ItemProductAssignRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public override async Task<ItemProductAssign> UpdateAsync(ItemProductAssign obj)
        {
            var existing = await _db.ItemProductAssign.FirstOrDefaultAsync(c => c.Id == obj.Id);
            if (existing != null)
            {
                existing.ItemId = obj.ItemId;
                existing.ProuctName = obj.ProuctName;
                existing.CustId = obj.CustId;
                existing.Description = obj.Description;
                return existing;
            }

            return new ItemProductAssign();
        }
    }
}
