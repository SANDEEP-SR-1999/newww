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
    public class GroupingRepository : Repository<Grouping>, IGroupingRepository
    {
        private readonly ApplicationDbContext _db;
        public GroupingRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<(string Prefix, string FRCNo)> GetInitialPrefixAndFRCNoAsync()
        {
            var lastRecord = await _db.Grouping
                .OrderByDescending(g => g.ID)
                .FirstOrDefaultAsync();

            if (lastRecord != null)
            {
                if (int.TryParse(lastRecord.FRCNo, out int currentNo))
                {
                    return (lastRecord.Prefix, (currentNo + 1).ToString("D3"));
                }
                else
                {
                    return (lastRecord.Prefix, "001");
                }
            }
            else
            {
                return ("F-RC", "001");
            }
        }



        public override async Task<Grouping> UpdateAsync(Grouping obj)
        {
            var existing = await _db.Grouping.FirstOrDefaultAsync(m => m.ID == obj.ID);
            if (existing != null)
            {
                existing.FRCNo = obj.FRCNo;
                existing.Prefix = obj.Prefix;
                existing.LeadTime = obj.LeadTime;
                existing.ModifiedBy = obj.ModifiedBy;
                existing.ModifiedDate = DateTime.Now;

                return existing;
            }

            return new Grouping();
        }

    }
}
