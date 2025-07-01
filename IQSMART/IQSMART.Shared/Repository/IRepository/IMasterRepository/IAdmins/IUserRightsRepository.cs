using IQSMART.Shared.Data.Master.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdminRepository
{
    public interface IUserRightsRepository : IRepository<UserRight>
    {
        Task<List<UserRight>> GetUserRightsWithScreensAsync(int userId);
    }
}
