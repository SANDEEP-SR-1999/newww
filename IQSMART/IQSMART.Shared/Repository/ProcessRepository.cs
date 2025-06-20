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
    public class ProcessRepository : Repository<Process>, IProcessRepository
    {
        private readonly ApplicationDbContext _db;

        public ProcessRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public override async Task<Process> UpdateAsync(Process obj)
        {
            var existing = await _db.Process.FirstOrDefaultAsync(f => f.ProcessId == obj.ProcessId);
            if (existing != null)
            {
                existing.ProcessName = obj.ProcessName;
                existing.HrlyRate = obj.HrlyRate;
                existing.CreatedBy = obj.CreatedBy;
                existing.CreatedDate = obj.CreatedDate;
                return existing;
            }

            return new Process();
        }
    }
}
