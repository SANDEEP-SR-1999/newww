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
    public class GroupingSubRepository : Repository<GroupingSub>, IGroupingSubRepository
    {
        private readonly ApplicationDbContext _db;
        public GroupingSubRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public override async Task<GroupingSub> UpdateAsync(GroupingSub obj)
        {
            var existing = await _db.GroupingSub.FirstOrDefaultAsync(g => g.GroupingId == obj.GroupingId);
            if (existing != null)
            {
                existing.SlNo = obj.SlNo;
                existing.Factors = obj.Factors;
                existing.Processid = obj.Processid;

                return existing;
            }

            return new GroupingSub();
        }

    }
}
