using IQSMART.Shared.Data.Master.MasterScreeenManagement_Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IMasterSettings
{
    public interface ICorrespondanceRepository : IRepository<Correspondence>
    {
        Task<(int uploaded, int total)> GetCorrespondenceStatusAsync(string referenceType, int referenceId, string documentType);

    }
}
