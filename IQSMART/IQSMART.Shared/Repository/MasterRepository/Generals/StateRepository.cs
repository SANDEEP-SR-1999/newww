using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.GeneralRepository
{
    public class StateRepository : Repository<State>, IStateRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _logs;
        public StateRepository(ApplicationDbContext db, ILoggingService loggingService  ) : base(db, loggingService)
        {
            _db = db;
            _logs = loggingService;
        }
    }
}
