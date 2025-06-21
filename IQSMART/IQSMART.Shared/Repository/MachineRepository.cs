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
    public class MachineRepository : Repository<Machine>, IMachineRepository
    {
        private readonly ApplicationDbContext _db;

        public MachineRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public override async Task<Machine> UpdateAsync(Machine obj)
        {
            var existing = await _db.Machine.FirstOrDefaultAsync(m => m.MachineId == obj.MachineId);
            if (existing != null)
            {
                existing.MachineName = obj.MachineName;
                existing.MachineCapacity = obj.MachineCapacity;
                existing.MachineModel = obj.MachineModel;
                existing.MachineAccuracy = obj.MachineAccuracy;
                existing.OtherDetails = obj.OtherDetails;
                existing.MachineHrRate = obj.MachineHrRate;
                existing.ModifiedBy = obj.ModifiedBy;
                existing.ModifiedDate = DateTime.Now;
                existing.SerialNo = obj.SerialNo;
                existing.Identification = obj.Identification;
                existing.Location = obj.Location;
                existing.Make = obj.Make;

                return existing;
            }

            return new Machine();
        }

    }
}
