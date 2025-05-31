using IQSMART.Shared.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository.IRepository
{
    public interface ICategoryRepository
    {
        public Category Create(Category obj);
        public Category Update(Category obj);
        public  bool Delete(int CategoryCode);
        public Category Get(int CategoryCode);
        public IEnumerable<Category> GetAll();
    }
}
