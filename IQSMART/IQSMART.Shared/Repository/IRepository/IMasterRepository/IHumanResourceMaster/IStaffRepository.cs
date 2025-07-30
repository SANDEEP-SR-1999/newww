using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using IQSMART.Shared.Data.Master.HumanResourceMaster_Module.IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster
{
    public interface IStaffRepository : IRepository<Staff>
    {
        Task<Staff> SaveAsync(Staff staff);
        Task<IEnumerable<Staff>> GetAllIncludingAsync(params Expression<Func<Staff, object>>[] includes);

    }
}
