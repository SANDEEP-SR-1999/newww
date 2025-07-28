using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.General;
using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using IQSMART.Shared.Repository;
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

        public async Task<(int uploaded, int total)> GetCorrespondenceStatusAsync(string referenceType, int referenceId)
        {
            // x = Uploaded count for specific record
            int uploaded = await _db.Correspondences
                .Where(c => c.ReferenceType == referenceType && c.ReferenceId == referenceId)
                .CountAsync();

            // y = Total number of distinct ReferenceIds for the screen with at least one uploaded correspondence
            int total = await _db.Correspondences
                .Where(c => c.ReferenceType == referenceType)
                .CountAsync();

            return (uploaded, total);
        }
    }
}
