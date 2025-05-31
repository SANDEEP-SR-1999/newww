using IQSMART.Shared.Data;
using IQSMART.Shared.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Category Create(Category obj)
        {
            _db.Category.Add(obj);
            _db.SaveChanges();
            return obj;
        }

        public bool Delete(int CategoryCode)
        {
            var obj = _db.Category.FirstOrDefault(u => u.CategoryCode == CategoryCode);
            if (obj != null)
            {
                _db.Category.Remove(obj);
                return _db.SaveChanges() > 0;
            }
            return false;
        }

        public Category Get(int CategoryCode)
        {
            var obj = _db.Category.FirstOrDefault(u => u.CategoryCode == CategoryCode);
            if (obj == null)
            {
                return new Category();
            }
            return obj;

        }
        public IEnumerable<Category> GetAll()
        {
            return _db.Category.ToList();
        }

        public Category Update(Category obj)
        {
            var existingObj = _db.Category.FirstOrDefault(u => u.CategoryCode == obj.CategoryCode);
            if (existingObj != null)
            {
                existingObj.CategoryName = obj.CategoryName;
                existingObj.CategoryDesc = obj.CategoryDesc;
                _db.SaveChanges();
                return existingObj;
            }
            return new Category();
        }
    }
}
