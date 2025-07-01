using IQSMART.Shared.Data.Master.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<Category>> GetByNameFilterAsync(string name);
    }

}
