using IQSMART.Shared.Data.Master.Admin_Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IAdmins
{
    public interface IUserAuthorityRepository : IRepository<UserAuthority>
    {
        Task<IEnumerable<UserAuthority>> GetAllWithUserAsync();
    }
}
