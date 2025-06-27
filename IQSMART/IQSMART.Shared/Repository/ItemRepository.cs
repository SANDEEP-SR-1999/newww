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
    public class ItemRepository : Repository<Item>, IItemRepository
    {
        private readonly ApplicationDbContext _db;

        public ItemRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public override async Task<IEnumerable<Item>> GetAllAsync()
        {
            return await _db.Item
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.RawMaterial)
                .ToListAsync();
        }


        public override async Task<Item> UpdateAsync(Item obj)
        {
            var existing = await _db.Item.FirstOrDefaultAsync(i => i.ItemId == obj.ItemId);
            if (existing != null)
            {
                // General Details
                existing.ItemCode = obj.ItemCode;
                existing.ItemName = obj.ItemName;
                existing.Specification = obj.Specification;
                existing.DrawingNo = obj.DrawingNo;
                existing.Barcode = obj.Barcode;
                existing.QRCode = obj.QRCode;
                existing.ImagePath = obj.ImagePath;

                // Categorization
                existing.CategoryCode = obj.CategoryCode;
                existing.Hide = obj.Hide;

                // Units
                existing.MeasureUnit = obj.MeasureUnit;
                existing.PurchaseUnit = obj.PurchaseUnit;
                existing.UnitConvert = obj.UnitConvert;

                // Inventory
                existing.RackNo = obj.RackNo;
                existing.ROL = obj.ROL;
                existing.MOL = obj.MOL;
                existing.leadTime = obj.leadTime;
                existing.PartWeight = obj.PartWeight;
                existing.BinLocation = obj.BinLocation;
                existing.ConsiderAsRm = obj.ConsiderAsRm;

                // Physical Properties
                existing.Make = obj.Make;
                existing.Shape = obj.Shape;
                existing.Density = obj.Density;
                existing.Length = obj.Length;
                existing.Width = obj.Width;
                existing.Height = obj.Height;
                existing.Thickness = obj.Thickness;
                existing.WallThickness = obj.WallThickness;
                existing.OuterDia = obj.OuterDia;
                existing.InnerDia = obj.InnerDia;
                existing.Weight = obj.Weight;

                // Pricing & Tax
                existing.Rate = obj.Rate;
                existing.AltRate = obj.AltRate;
                existing.HSNCode = obj.HSNCode;
                existing.SACCode = obj.SACCode;
                existing.IsServcS = obj.IsServcS;
                existing.IsServcL = obj.IsServcL;
                existing.CGST = obj.CGST;
                existing.SGST = obj.SGST;
                existing.IGST = obj.IGST;

                // Revision
                existing.Rev = obj.Rev;
                existing.RevItemId = obj.RevItemId;

                // Audit
                existing.ModifiedDate = DateTime.Now;
                existing.ModifiedBy = obj.ModifiedBy;

                await _db.SaveChangesAsync();
                return existing;
            }

            return new Item(); // Or throw an exception if update fails
        }

    }
}
