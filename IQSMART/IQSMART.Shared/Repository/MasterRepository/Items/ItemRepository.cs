using DocumentFormat.OpenXml.InkML;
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
            var item = await _db.Item
                .Where(x => x.ItemCode == itemCode)
                .Select(x => x.ItemId)
                .FirstOrDefaultAsync();

            return item;
        }

        public override async Task<IEnumerable<Item>> GetAllAsync(bool asNoTracking = false)
        {
            return await _db.Item
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.RawMaterial)
                .Include(i => i.UOM)
                .ToListAsync();
        }

        public override async Task<Item> GetAsync(int id)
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
                var existing = await _db.Item.AsNoTracking().FirstOrDefaultAsync(i => i.ItemId == obj.ItemId);
                if (existing == null)
                    return new Item();

                var changes = new StringBuilder();

                void LogIfChanged<T>(string propName, T? oldVal, T? newVal)
                {
                    if (!EqualityComparer<T>.Default.Equals(oldVal, newVal))
                    {
                        changes.AppendLine($"{propName}: '{oldVal}' → '{newVal}'");
                    }
                }

                LogIfChanged(nameof(existing.ItemCode), existing.ItemCode, obj.ItemCode);
                LogIfChanged(nameof(existing.ItemName), existing.ItemName, obj.ItemName);
                LogIfChanged(nameof(existing.Specification), existing.Specification, obj.Specification);
                LogIfChanged(nameof(existing.DrawingNo), existing.DrawingNo, obj.DrawingNo);
                LogIfChanged(nameof(existing.Barcode), existing.Barcode, obj.Barcode);
                LogIfChanged(nameof(existing.QRCode), existing.QRCode, obj.QRCode);
                LogIfChanged(nameof(existing.ImagePath), existing.ImagePath, obj.ImagePath);
                LogIfChanged(nameof(existing.BtOtorMfg), existing.BtOtorMfg, obj.BtOtorMfg);

                LogIfChanged(nameof(existing.Category.CategoryName), existing.Category?.CategoryName, obj.Category?.CategoryName);
                LogIfChanged(nameof(existing.RawMaterial.Materials), existing.RawMaterial?.Materials, obj.RawMaterial?.Materials);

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
                LogIfChanged(nameof(existing.ModifiedBy), existing.ModifiedBy, obj.ModifiedBy);
                LogIfChanged(nameof(existing.ModifiedDate), existing.ModifiedDate, DateTime.Now);

                if (changes.Length == 0)
                    return existing;

                // 🔸 Update entity
                var tracked = await _db.Item.FirstOrDefaultAsync(i => i.ItemId == obj.ItemId);
                if (tracked != null)
                {
                    tracked.ItemCode = obj.ItemCode;
                    tracked.ItemName = obj.ItemName;
                    tracked.Specification = obj.Specification;
                    tracked.DrawingNo = obj.DrawingNo;
                    tracked.Barcode = obj.Barcode;
                    tracked.QRCode = obj.QRCode;
                    tracked.ImagePath = obj.ImagePath;
                    tracked.BtOtorMfg = obj.BtOtorMfg;
                    tracked.CategoryCode = obj.CategoryCode;
                    tracked.RmId = obj.RmId;
                    tracked.Hide = obj.Hide;
                    tracked.MeasureUnit = obj.MeasureUnit;
                    tracked.PurchaseUnit = obj.PurchaseUnit;
                    tracked.UnitConvert = obj.UnitConvert;
                    tracked.RackNo = obj.RackNo;
                    tracked.ROL = obj.ROL;
                    tracked.MOL = obj.MOL;
                    tracked.leadTime = obj.leadTime;
                    tracked.PartWeight = obj.PartWeight;
                    tracked.BinLocation = obj.BinLocation;
                    tracked.ConsiderAsRm = obj.ConsiderAsRm;
                    tracked.Make = obj.Make;
                    tracked.Shape = obj.Shape;
                    tracked.Density = obj.Density;
                    tracked.Length = obj.Length;
                    tracked.Width = obj.Width;
                    tracked.Height = obj.Height;
                    tracked.Thickness = obj.Thickness;
                    tracked.WallThickness = obj.WallThickness;
                    tracked.OuterDia = obj.OuterDia;
                    tracked.InnerDia = obj.InnerDia;
                    tracked.Weight = obj.Weight;
                    tracked.Rate = obj.Rate;
                    tracked.AltRate = obj.AltRate;
                    tracked.HSNCode = obj.HSNCode;
                    tracked.SACCode = obj.SACCode;
                    tracked.IsServcS = obj.IsServcS;
                    tracked.IsServcL = obj.IsServcL;
                    tracked.CGST = obj.CGST;
                    tracked.SGST = obj.SGST;
                    tracked.IGST = obj.IGST;
                    tracked.Rev = obj.Rev;
                    tracked.RevItemId = obj.RevItemId;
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
