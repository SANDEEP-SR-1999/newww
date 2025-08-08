using IQSMART.Shared.Data.Master.HumanResourceMaster_Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IHumanResourceMaster
{
    public interface IStaffFamilyDetailRepository : IRepository<StaffFamilyDetails>
    {
        Task<bool> ExistsByNameAsync(string Name, int? excludeId = null);
        Task DeleteByStaffIdAsync(int staffId);
    }
}
