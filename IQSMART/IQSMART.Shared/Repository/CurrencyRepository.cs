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
    public class CurrencyRepository : Repository<Currency>, ICurrencyRepository
    {
        private readonly ApplicationDbContext _db;

        public CurrencyRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public async Task<bool> ExistsByNameAsync(string CurrencyName, int? excludeId = null)
        {
            return await _db.Currency.AnyAsync(c => c.CurrName == CurrencyName && (!excludeId.HasValue || c.CurrId != excludeId.Value));
        }
        public override async Task<Currency> UpdateAsync(Currency obj)
        {
            var existing = await _db.Currency.FirstOrDefaultAsync(c => c.CurrId == obj.CurrId);
            if (existing != null)
            {
                existing.CurrName = obj.CurrName;
                existing.CurrSub = obj.CurrSub;
                return existing;
            }

            return new Currency();
        }
    }
}
