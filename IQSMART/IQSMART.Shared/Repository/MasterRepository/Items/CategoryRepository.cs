using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public CategoryRepository(
            ApplicationDbContext db,
            ILoggingService loggingService,
            CurrentUserService currentUserService) : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<List<Category>> GetByNameFilterAsync(string name)
        {
            return await _db.Category
                .Where(c => c.CategoryName.Contains(name))
                .ToListAsync();
        }

        public override async Task<Category> UpdateAsync(Category obj)
        {
            try
            {
                var existing = await _db.Category
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CategoryCode == obj.CategoryCode);

                if (existing == null)
                    return new Category();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propertyName, T? oldValue, T? newValue)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                    {
                        changes.AppendLine($"{propertyName}: '{oldValue}' → '{newValue}'");
                    }
                }

                LogIfChanged(nameof(existing.CategoryName), existing.CategoryName, obj.CategoryName);
                LogIfChanged(nameof(existing.CategoryDesc), existing.CategoryDesc, obj.CategoryDesc);

                if (changes.Length == 0)
                    return existing; // No changes, return original

                var tracked = await _db.Category
                    .FirstOrDefaultAsync(c => c.CategoryCode == obj.CategoryCode);

                if (tracked != null)
                {
                    tracked.CategoryName = obj.CategoryName;
                    tracked.CategoryDesc = obj.CategoryDesc;
                    tracked.ModifiedBy = obj.ModifiedBy;
                    tracked.ModifiedDate = DateTime.Now;

                    await _db.SaveChangesAsync();

                    await _loggingService.LogUserAction(
                        UserName: await _currentUserService.GetUsernameAsync(),
                        Machine: _currentUserService.MachineName,
                        IP_Address: _currentUserService.IpAddress,
                        screen: "Category Master",
                        action: "Category data modified",
                        additionalInfo: changes.ToString()
                    );

                    return tracked;
                }

                return new Category();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, $"Error in {nameof(UpdateAsync)} (Category)");
                return new Category();
            }
        }
    }
}
