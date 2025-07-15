using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Repository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.MasterSettings
{
    public class CorrespondanceRepository : Repository<Correspondence>, ICorrespondanceRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public CorrespondanceRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<List<Correspondence>> GetByReferenceAsync(string type, int id)
        {
            return await _db.Correspondences
                .Where(c => c.ReferenceType == type && c.ReferenceId == id)
                .ToListAsync();
        }

        public async Task<int> GetCountByReferenceAsync(string type, int id)
        {
            return await _db.Correspondences
                .Where(c => c.ReferenceType == type && c.ReferenceId == id)
                .CountAsync();
        }

        public async Task<int> GetTotalByTypeAsync(string type)
        {
            return await _db.Correspondences
                .Where(c => c.ReferenceType == type)
                .CountAsync();
        }
    }


}
