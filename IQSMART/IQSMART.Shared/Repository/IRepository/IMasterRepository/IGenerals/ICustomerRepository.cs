using IQSMART.Shared.Data.Master.General;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetCustomerWithAllRelatedDataAsync(int id);
    }
}
