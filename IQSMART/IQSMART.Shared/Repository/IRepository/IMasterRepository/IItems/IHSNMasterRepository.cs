using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface IHSNMasterRepository : IRepository<HSNMaster>
    {
        void AddRange(IEnumerable<HSNMaster> entities);

        Task<List<string>> GetExistingHSNCodesAsync(List<string> hsnCodes);
    }
}
