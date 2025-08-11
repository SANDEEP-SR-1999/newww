using IQSMART.Shared.Data.Master.Inventory;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface IItemRepository : IRepository<Item>
    {
        Task<int> GetItemIdByCodeAsync(string itemCode);
    }
}
