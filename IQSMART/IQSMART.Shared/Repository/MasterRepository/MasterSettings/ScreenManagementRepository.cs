using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.MasterScreeenManagement;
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
    public class ScreenManagementRepository : Repository<ScreenManagement>, IScreenManagementRepository
    {
        private readonly ApplicationDbContext _db;
        protected readonly ILoggingService _logs;   
        public ScreenManagementRepository(ApplicationDbContext db,ILoggingService loggingService) : base(db, loggingService)
        {
            _db = db;
            _logs = loggingService;
        }

        public async Task<bool> IsFeatureEnabledAsync(string screenName, string displayName)
        {
            return await _db.ScreenManagements.AnyAsync(s =>
                s.ScreenName == screenName &&
                s.Display == displayName &&
                s.Required == true);
        }
    }

}
