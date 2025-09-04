using DocumentFormat.OpenXml.InkML;
using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
using IQSMART.Shared.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace IQSMART.Shared.Repository.MasterRepository.ItemsRepository
{
    public class ItemRepository : Repository<Item>, IItemRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoggingService _loggingService;
        private readonly CurrentUserService _currentUserService;

        public ItemRepository(ApplicationDbContext db, ILoggingService loggingService, CurrentUserService currentUserService)
            : base(db, loggingService)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
        }

        public async Task<List<Item>> GetItemsByCategoryCodeAsync(int categoryCode)
        {
            try
            {
                return await _db.Item
                    .AsNoTracking()
                    .Where(i => i.CategoryCode == categoryCode)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository.GetItemsByCategoryCodeAsync method");
                return new List<Item>(); // Or return null based on your use case
            }
        }

        public async Task UpdateRateByItemIdAsync(int itemId, float rate)
        {
            try
            {
                await _db.Database.ExecuteSqlRawAsync(
                    "UPDATE Item SET Rate = {0} WHERE ItemId = {1}", rate, itemId);

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Item Rate Updation",
                    action: "Item Rate modified",
                    additionalInfo: $"ItemId:{itemId} and Rate:{rate}"
                );
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository.UpdateRateByItemIdAsync method");
            }
        }


        public async Task<int> GetItemIdByCodeAsync(string itemCode)
        {
            return await _db.Item
                .Where(x => x.ItemCode == itemCode)
                .Select(x => x.ItemId)
                .FirstOrDefaultAsync();
        }

        public override async Task<IEnumerable<Item>> GetAllAsync(bool asNoTracking = false)
        {
            var query = _db.Item
                .Include(i => i.Category)
                .Include(i => i.RawMaterial)
                .Include(i => i.UOM);

            return asNoTracking ? await query.AsNoTracking().ToListAsync() : await query.ToListAsync();
        }

        public override async Task<Item?> GetAsync(int id)
        {
            return await _db.Item
                .Include(i => i.Category)
                .Include(i => i.RawMaterial)
                .Include(i => i.UOM)
                .FirstOrDefaultAsync(i => i.ItemId == id);
        }

        public override async Task<Item> UpdateAsync(Item obj)
        {
            try
            {
                var tracked = await _db.Item.FirstOrDefaultAsync(i => i.ItemId == obj.ItemId);
                if (tracked == null)
                    return new Item();

                var originalValues = _db.Entry(tracked).OriginalValues.Clone();

                // Apply updated values to the tracked entity
                _db.Entry(tracked).CurrentValues.SetValues(obj);

                var changes = new StringBuilder();
                foreach (var prop in _db.Entry(tracked).Properties)
                {
                    var oldVal = originalValues[prop.Metadata.Name]?.ToString() ?? "null";
                    var newVal = prop.CurrentValue?.ToString() ?? "null";

                    if (oldVal != newVal)
                    {
                        changes.AppendLine($"{prop.Metadata.Name}: '{oldVal}' → '{newVal}'");
                    }
                }

                if (changes.Length == 0)
                    return tracked; // No changes detected

                // Update audit fields
                tracked.ModifiedDate = DateTime.Now;
                tracked.ModifiedBy = obj.ModifiedBy;

                await _loggingService.LogUserAction(
                    UserName: await _currentUserService.GetUsernameAsync(),
                    Machine: _currentUserService.MachineName,
                    IP_Address: _currentUserService.IpAddress,
                    screen: "Item Master",
                    action: "Item data modified",
                    additionalInfo: changes.ToString()
                );

                return tracked;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository.UpdateAsync");
                return new Item();
            }
        }


        public async Task<IEnumerable<ItemVM>> SearchItemsAsync(string searchText)
        {
            return await _db.Item
                .Where(i => i.ItemCode.Contains(searchText) || i.ItemName.Contains(searchText))
                .Select(i => new ItemVM
                {
                    ItemId = i.ItemId,
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    HsnCode = i.HSNCode,
                    SacCode = i.SACCode,
                    measureUnit = i.MeasureUnit,
                    Rate = i.Rate,
                    CGstRate = i.CGST,
                    SGstRate = i.SGST,
                    IGstRate = i.SGST
                })
                .Take(50)
                .ToListAsync();
        }

    }
}
