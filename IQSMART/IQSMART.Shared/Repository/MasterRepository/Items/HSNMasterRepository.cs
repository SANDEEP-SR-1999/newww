using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class HSNMasterRepository : Repository<HSNMaster>, IHSNMasterRepository
    {
        private readonly ApplicationDbContext _db;
        public HSNMasterRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void AddRange(IEnumerable<HSNMaster> entities)
        {
            _db.HSNMaster.AddRange(entities);
        }
        public async Task<List<string>> GetExistingHSNCodesAsync(List<string> hsnCodes)
        {
            return await _db.Set<HSNMaster>()
                .Where(h => hsnCodes.Contains(h.HSNcode))
                .Select(h => h.HSNcode)
                .ToListAsync();
        }

    }
}
