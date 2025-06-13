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
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<bool> ExistsByNameAsync(string categoryName, int? excludeId = null)
        {
            return await _db.Category.AnyAsync(c =>
                c.CategoryName == categoryName &&
                (!excludeId.HasValue || c.CategoryCode != excludeId.Value));
        }
        public async Task<List<Category>> GetByNameFilterAsync(string name)
        {
            return await _db.Category
                .Where(c => c.CategoryName.Contains(name))
                .ToListAsync();
        }

        public override async Task<Category> UpdateAsync(Category obj)
        {
            var existing = await _db.Category.FirstOrDefaultAsync(c => c.CategoryCode == obj.CategoryCode);
            if (existing != null)
            {
                existing.CategoryName = obj.CategoryName;
                existing.CategoryDesc = obj.CategoryDesc;
                return existing;
            }

            return new Category();
        }
    }

}
