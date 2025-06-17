using IQSMART.Shared.Data;
using IQSMART.Shared.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository
{
    public class UserRightsRepository :  Repository<UserRights>, IUserRightsRepository
    {
        private readonly ApplicationDbContext _db;
        public UserRightsRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
    }
}
