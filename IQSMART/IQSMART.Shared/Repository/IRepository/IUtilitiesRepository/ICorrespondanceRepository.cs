using IQSMART.Shared.Data.Utilities.Correspondence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IUtilitiesRepository
{
    public interface ICorrespondanceRepository : IRepository<Correspondence>
    {
        Task<(int uploaded, int total)> GetCorrespondenceStatusAsync(string referenceType, int referenceId, string documentType);

    }
}
