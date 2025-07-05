using IQSMART.Shared.Data.Master.Inventory_module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItems
{
    public interface IAssemblyRepository : IRepository<AssmblyDef>
    {
        Task<AssmblyDef?> GetByAssmblyIdAsync(int assmblyId);

        Task<bool> ExistsAsync(int assemblyId, int itemId);
        Task<int> GetNextSlNoAsync(int assemblyId);

    }
}
