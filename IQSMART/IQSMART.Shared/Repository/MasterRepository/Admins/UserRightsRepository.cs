using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Admin;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository;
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

        public UserRightsRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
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
