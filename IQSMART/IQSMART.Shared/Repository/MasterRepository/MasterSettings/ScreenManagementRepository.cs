using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.MasterScreeenManagement;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings;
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
        public ScreenManagementRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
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
