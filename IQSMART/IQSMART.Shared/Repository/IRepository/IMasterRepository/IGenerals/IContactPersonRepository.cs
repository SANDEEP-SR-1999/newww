using IQSMART.Shared.Data.Master.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IGeneralRepository
{
    public interface IContactPersonRepository : IRepository<ContactPerson>
    {
        Task<bool> ExistsByNameAsync(string ContactPersonName, int? excludeId = null);
    }
}
