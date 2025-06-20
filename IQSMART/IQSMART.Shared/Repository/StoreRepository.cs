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
    public class StoreRepository : Repository<Store>, IStoreRepository
    {
        private readonly ApplicationDbContext _db;
        public StoreRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public override async Task<Store> UpdateAsync(Store obj)
        {
            var existing = await _db.Stores.FirstOrDefaultAsync(s => s.StoreId == obj.StoreId);
            if (existing != null)
            {
                existing.StoreName = obj.StoreName;
                existing.StoreDesc = obj.StoreDesc;
                existing.CanIssue = obj.CanIssue;
                existing.CanAdd = obj.CanAdd;
                existing.CreatedBy = obj.CreatedBy ?? existing.CreatedBy;
                existing.CreatedDate = obj.CreatedDate ?? existing.CreatedDate;
                existing.ModifiedBy = obj.ModifiedBy;
                existing.ModifiedDate = DateTime.Now;
            }
            return existing!;
        }
    }
}
