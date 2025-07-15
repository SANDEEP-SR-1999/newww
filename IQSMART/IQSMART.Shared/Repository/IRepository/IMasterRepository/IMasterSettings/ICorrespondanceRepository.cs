using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings
{
    public interface ICorrespondanceRepository: IRepository<Correspondence>
    {
        Task<List<Correspondence>> GetByReferenceAsync(string type, int id);
        Task<int> GetCountByReferenceAsync(string type, int id);
        Task<int> GetTotalByTypeAsync(string type);
    }
}
