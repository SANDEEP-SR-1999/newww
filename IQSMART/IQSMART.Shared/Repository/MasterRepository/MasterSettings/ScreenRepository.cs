using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.MasterScreeenManagement;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings;
using IQSMART.Shared.Services;

namespace IQSMART.Shared.Repository.MasterRepository.MasterSettings
{
    public class ScreenRepository : Repository<Screens>, IScreenRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        public ScreenRepository(ApplicationDbContext db, ILoggingService loggingService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
        }
    }
}
