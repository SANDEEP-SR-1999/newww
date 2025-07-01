using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.MasterScreeenManagement;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.MasterSettings
{
    public class ScreenRepository : Repository<Screens>, IScreenRepository
    {
        private readonly ApplicationDbContext _db;
        public ScreenRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
    }
}
