using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface IGroupingSubRepository : IRepository<GroupingSub>
    {
        Task<List<ProcessFlowChart>> GetProcessFlowChartsByGroupingId(int groupingId);
    }
}
