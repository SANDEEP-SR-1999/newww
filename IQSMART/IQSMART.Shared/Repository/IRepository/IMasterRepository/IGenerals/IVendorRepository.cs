using IQSMART.Shared.Data.Master.General;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository
{
    public interface IVendorRepository : IRepository<Vendor>
    {
        Task<bool> ExistsByNameAsync(string VendorName, int? excludeId = null);
    }
}
