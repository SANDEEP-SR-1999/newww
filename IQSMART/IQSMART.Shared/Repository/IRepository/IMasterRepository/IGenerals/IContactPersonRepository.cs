using IQSMART.Shared.Data.Master.General;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository
{
    public interface IContactPersonRepository : IRepository<ContactPerson>
    {
        Task DeleteByCustIdAsync(int custId);
    }
}
