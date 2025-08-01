using IQSMART.Shared.Data;
using IQSMART.Shared.Data.Master.Inventory;
using IQSMART.Shared.Repository.IRepository.IMasterRepository.IItemRepository;
using IQSMART.Shared.Services;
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
            : base(db)
        {
            _db = db;
            _loggingService = loggingService;
            _currentUserService = currentUserService;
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
                var existing = await _db.Item
                    .AsNoTracking()
                    .Include(i => i.Category)
                    .Include(i => i.RawMaterial)
                    .FirstOrDefaultAsync(i => i.ItemId == obj.ItemId);

                if (existing == null)
                    return new Item();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                }

                // Compare important fields
                LogIfChanged(nameof(existing.ItemCode), existing.ItemCode, obj.ItemCode);
                LogIfChanged(nameof(existing.ItemName), existing.ItemName, obj.ItemName);
                LogIfChanged(nameof(existing.Specification), existing.Specification, obj.Specification);
                LogIfChanged(nameof(existing.DrawingNo), existing.DrawingNo, obj.DrawingNo);
                LogIfChanged(nameof(existing.Barcode), existing.Barcode, obj.Barcode);
                LogIfChanged(nameof(existing.QRCode), existing.QRCode, obj.QRCode);
                LogIfChanged(nameof(existing.ImagePath), existing.ImagePath, obj.ImagePath);
                LogIfChanged(nameof(existing.BtOtorMfg), existing.BtOtorMfg, obj.BtOtorMfg);
                LogIfChanged(nameof(existing.CategoryCode), existing.CategoryCode, obj.CategoryCode);
                LogIfChanged(nameof(existing.RmId), existing.RmId, obj.RmId);
                LogIfChanged(nameof(existing.Hide), existing.Hide, obj.Hide);
                LogIfChanged(nameof(existing.MeasureUnit), existing.MeasureUnit, obj.MeasureUnit);
                LogIfChanged(nameof(existing.PurchaseUnit), existing.PurchaseUnit, obj.PurchaseUnit);
                LogIfChanged(nameof(existing.UnitConvert), existing.UnitConvert, obj.UnitConvert);
                LogIfChanged(nameof(existing.RackNo), existing.RackNo, obj.RackNo);
                LogIfChanged(nameof(existing.ROL), existing.ROL, obj.ROL);
                LogIfChanged(nameof(existing.MOL), existing.MOL, obj.MOL);
                LogIfChanged(nameof(existing.leadTime), existing.leadTime, obj.leadTime);
                LogIfChanged(nameof(existing.PartWeight), existing.PartWeight, obj.PartWeight);
                LogIfChanged(nameof(existing.BinLocation), existing.BinLocation, obj.BinLocation);
                LogIfChanged(nameof(existing.ConsiderAsRm), existing.ConsiderAsRm, obj.ConsiderAsRm);
                LogIfChanged(nameof(existing.Make), existing.Make, obj.Make);
                LogIfChanged(nameof(existing.Shape), existing.Shape, obj.Shape);
                LogIfChanged(nameof(existing.Density), existing.Density, obj.Density);
                LogIfChanged(nameof(existing.Length), existing.Length, obj.Length);
                LogIfChanged(nameof(existing.Width), existing.Width, obj.Width);
                LogIfChanged(nameof(existing.Height), existing.Height, obj.Height);
                LogIfChanged(nameof(existing.Thickness), existing.Thickness, obj.Thickness);
                LogIfChanged(nameof(existing.WallThickness), existing.WallThickness, obj.WallThickness);
                LogIfChanged(nameof(existing.OuterDia), existing.OuterDia, obj.OuterDia);
                LogIfChanged(nameof(existing.InnerDia), existing.InnerDia, obj.InnerDia);
                LogIfChanged(nameof(existing.Weight), existing.Weight, obj.Weight);
                LogIfChanged(nameof(existing.Rate), existing.Rate, obj.Rate);
                LogIfChanged(nameof(existing.AltRate), existing.AltRate, obj.AltRate);
                LogIfChanged(nameof(existing.HSNCode), existing.HSNCode, obj.HSNCode);
                LogIfChanged(nameof(existing.SACCode), existing.SACCode, obj.SACCode);
                LogIfChanged(nameof(existing.IsServcS), existing.IsServcS, obj.IsServcS);
                LogIfChanged(nameof(existing.IsServcL), existing.IsServcL, obj.IsServcL);
                LogIfChanged(nameof(existing.CGST), existing.CGST, obj.CGST);
                LogIfChanged(nameof(existing.SGST), existing.SGST, obj.SGST);
                LogIfChanged(nameof(existing.IGST), existing.IGST, obj.IGST);
                LogIfChanged(nameof(existing.Rev), existing.Rev, obj.Rev);
                LogIfChanged(nameof(existing.RevItemId), existing.RevItemId, obj.RevItemId);

                if (changes.Length == 0)
                    return existing;

                // Fetch fresh entity and update
                var tracked = await _db.Item.FirstOrDefaultAsync(i => i.ItemId == obj.ItemId);
                if (tracked != null)
                {
                    _db.Entry(tracked).CurrentValues.SetValues(obj);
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

                    await _db.SaveChangesAsync();
                    return tracked;
                }

                return existing;
            }
            catch (Exception ex)
            {
                await _loggingService.LogDeveloperError(ex, "Error in ItemRepository.UpdateAsync");
                return new Item();
            }
        }
    }
}
