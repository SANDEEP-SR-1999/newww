using IQSMART.Shared.Data.Master.Inventory;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface IGroupingRepository : IRepository<Grouping>
    {
        Task<(string Prefix, string FRCNo)> GetInitialPrefixAndFRCNoAsync();

    }
}
