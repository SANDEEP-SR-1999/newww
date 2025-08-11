using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.MasterRepository.AdminRepository
{
    public class UserRightsRepository :  Repository<UserRight>, IUserRightsRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;

        public UserRightsRepository(ApplicationDbContext db, ILoggingService loggingService) : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
        }


        public async Task<List<UserRight>> GetUserRightsWithScreensAsync(int userId)
        {
            return await _db.Set<UserRight>()
                .Include(r => r.Screens)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }
    }
}
