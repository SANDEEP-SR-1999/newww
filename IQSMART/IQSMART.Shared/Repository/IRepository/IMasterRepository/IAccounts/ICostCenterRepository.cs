using IQSMART.Shared.Data.Master.Accounts_Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IAccounts
{
    public interface ICostCenterRepository : IRepository<CostCenter>
    {
        Task<string?> GetLastProjectNoByTypeAsync(int typeOfProjectId);
        Task<CostCenter?> GetCostCenterWithAllRelatedDataAsync(int id);

    }
}
