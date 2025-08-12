using IQSMART.Shared.Data.Master.Inventory;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface IItemRepository : IRepository<Item>
    {
        Task<List<Item>> GetItemsByCategoryCodeAsync(int categoryCode);
        Task<int> GetItemIdByCodeAsync(string itemCode);
        Task UpdateRateByItemIdAsync(int itemId, float rate);
    }
}
