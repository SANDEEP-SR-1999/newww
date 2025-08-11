using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Data.Master.Inventory_module;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface IGroupingSubRepository : IRepository<GroupingSub>
    {
        Task<List<ProcessFlowChart>> GetProcessFlowChartsByGroupingId(int groupingId);
    }
}
