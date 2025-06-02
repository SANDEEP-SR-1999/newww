using IQSMART.Shared.Data;
using IQSMART.Shared.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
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

        public async Task<Category> CreateAsync(Category obj)
        {
            await _db.Category.AddAsync(obj);
            await _db.SaveChangesAsync();
            return obj;
        }

        public async Task<bool> DeleteAsync(int CategoryCode)
        {
            var obj = await _db.Category.FirstOrDefaultAsync(u => u.CategoryCode == CategoryCode);
            if (obj != null)
            {
                _db.Category.Remove(obj);
                return (await _db.SaveChangesAsync()) > 0;
            }
            return false;
        }

        public async Task<Category> GetAsync(int CategoryCode)
        {
            var obj = await _db.Category.FirstOrDefaultAsync(u => u.CategoryCode == CategoryCode);
            if (obj == null)
            {
                return new Category();
            }
            return obj;

        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _db.Category.ToListAsync();
        }

        public async Task<Category> UpdateAsync(Category obj)
        {
            var existingObj = await _db.Category.FirstOrDefaultAsync(u => u.CategoryCode == obj.CategoryCode);
            if (existingObj != null)
            {
                existingObj.CategoryName = obj.CategoryName;
                existingObj.CategoryDesc = obj.CategoryDesc;
                await _db.SaveChangesAsync();
                return existingObj;
            }
            return new Category();
        }
    }
}
