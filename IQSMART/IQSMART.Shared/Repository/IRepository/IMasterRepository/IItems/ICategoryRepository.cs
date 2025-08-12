using IQSMART.Shared.Data.Master.Inventory;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<Category>> GetByNameFilterAsync(string name);
        Task<List<Category>> GetUsedCategoriesAsync();
    }

}
