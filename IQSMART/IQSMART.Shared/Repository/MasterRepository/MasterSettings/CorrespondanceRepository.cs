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
            : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<(int uploaded, int total)> GetCorrespondenceStatusAsync(string referenceType, int referenceId, string documentType)
        {
            // Uploaded: for this specific record and document type
            int uploaded = await _db.Correspondences
                .Where(c => c.ReferenceType == referenceType &&
                            c.ReferenceId == referenceId &&
                            c.DocumentType == documentType)
                .CountAsync();

            // Total: all documents of this type for the same ReferenceType
            int total = await _db.Correspondences
                .Where(c => c.ReferenceType == referenceType &&
                            c.DocumentType == documentType)
                .CountAsync();

            return (uploaded, total);
        }

    }
}
