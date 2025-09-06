using IQSMART.Shared.Data.Master.Accounts_Module;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccounts
{
    public interface ICostCenterRepository : IRepository<CostCenter>
    {
        Task update_CostCenter_Details(int costId);
        Task<string?> GetLastProjectNoByTypeAsync(int typeOfProjectId);
        Task<CostCenter?> GetCostCenterWithAllRelatedDataAsync(int id);

    }
}
