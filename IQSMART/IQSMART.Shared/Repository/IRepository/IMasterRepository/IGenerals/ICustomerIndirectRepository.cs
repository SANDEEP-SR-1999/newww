using IQSMART.Shared.Data.Master.General;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository
{
    public interface ICustomerIndirectRepository : IRepository<CustomerIndirect>
    {
        Task DeleteByCustIdAsync(int custId);
    }
}
