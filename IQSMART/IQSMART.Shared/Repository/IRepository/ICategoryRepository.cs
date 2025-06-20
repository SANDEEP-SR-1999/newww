using IQSMART.Shared.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<Category>> GetByNameFilterAsync(string name);
    }

}
