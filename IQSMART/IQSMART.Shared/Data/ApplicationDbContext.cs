using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IQSMART.Shared.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }

        public DbSet<Category> Category { get; set; }
        public DbSet<UOM> UOM { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().ToTable("Category");

            builder.Entity<Category>().HasData(
            new Category { CategoryCode = 1, CategoryName = "RAW MATERIAL", CategoryDesc = "Basic unprocessed materials used in the manufacturing of products.", IsSystemDefined = true },
            new Category { CategoryCode = 2, CategoryName = "COMPONENT", CategoryDesc = "Individual parts or elements that make up a final product or assembly.", IsSystemDefined = true },
            new Category { CategoryCode = 3, CategoryName = "ASSEMBLY", CategoryDesc = "A group of components put together to form a complete unit or system." , IsSystemDefined = true },
            new Category { CategoryCode = 4, CategoryName = "CUTTING TOOLS", CategoryDesc = "Tools used to remove material from a workpiece through cutting operations." , IsSystemDefined = true },
            new Category { CategoryCode = 5, CategoryName = "GAUGES & INSTRUMENTS", CategoryDesc = "Devices used for measuring, inspecting, or testing during production." , IsSystemDefined = true },
            new Category { CategoryCode = 6, CategoryName = "FIXTURES", CategoryDesc = "Custom supports or holders used to securely position workpieces during manufacturing." , IsSystemDefined = true },
            new Category { CategoryCode = 7, CategoryName = "SUB-ASSEMBLY", CategoryDesc = "An assembled unit that is part of a larger final assembly." , IsSystemDefined = true },
            new Category { CategoryCode = 8, CategoryName = "SEMI-FINISHED GOODS", CategoryDesc = "Partially completed products that require further processing before becoming final goods." , IsSystemDefined = true },
            new Category { CategoryCode = 9, CategoryName = "BOUGHTOUT ITEMS", CategoryDesc = "Standard items purchased from vendors and used directly in production or assembly." , IsSystemDefined = true }
        );

            builder.Entity<UOM>().ToTable("UOM");

            builder.Entity<UOM>().HasData(
                new UOM { UnitCode = "BAG", UnitDescription = "BAGS", IsSystemDefined = true },
                new UOM { UnitCode = "BAL", UnitDescription = "BALE", IsSystemDefined = true },
                new UOM { UnitCode = "BDL", UnitDescription = "BUNDLES", IsSystemDefined = true },
                new UOM { UnitCode = "BKL", UnitDescription = "BUCKLES", IsSystemDefined = true },
                new UOM { UnitCode = "BOU", UnitDescription = "BILLION OF UNITS", IsSystemDefined = true },
                new UOM { UnitCode = "BOX", UnitDescription = "BOX", IsSystemDefined = true },
                new UOM { UnitCode = "BTL", UnitDescription = "BOTTLES", IsSystemDefined = true },
                new UOM { UnitCode = "BUN", UnitDescription = "BUNCHES", IsSystemDefined = true },
                new UOM { UnitCode = "CAN", UnitDescription = "CANS", IsSystemDefined = true },
                new UOM { UnitCode = "CCM", UnitDescription = "CUBIC CENTIMETERS", IsSystemDefined = true },
                new UOM { UnitCode = "CMS", UnitDescription = "CENTIMETERS", IsSystemDefined = true },
                new UOM { UnitCode = "CBM", UnitDescription = "CUBIC METERS", IsSystemDefined = true },
                new UOM { UnitCode = "CTN", UnitDescription = "CARTONS", IsSystemDefined = true },
                new UOM { UnitCode = "DOZ", UnitDescription = "DOZENS", IsSystemDefined = true },
                new UOM { UnitCode = "DRM", UnitDescription = "DRUMS", IsSystemDefined = true },
                new UOM { UnitCode = "GGK", UnitDescription = "GREAT GROSS", IsSystemDefined = true },
                new UOM { UnitCode = "GMS", UnitDescription = "GRAMMES", IsSystemDefined = true },
                new UOM { UnitCode = "GRS", UnitDescription = "GROSS", IsSystemDefined = true },
                new UOM { UnitCode = "GYD", UnitDescription = "GROSS YARDS", IsSystemDefined = true },
                new UOM { UnitCode = "KGS", UnitDescription = "KILOGRAMS", IsSystemDefined = true },
                new UOM { UnitCode = "KLR", UnitDescription = "KILOLITRE", IsSystemDefined = true },
                new UOM { UnitCode = "KME", UnitDescription = "KILOMETRE", IsSystemDefined = true },
                new UOM { UnitCode = "LTR", UnitDescription = "LITRES", IsSystemDefined = true },
                new UOM { UnitCode = "MLS", UnitDescription = "MILLI LITRES", IsSystemDefined = true },
                new UOM { UnitCode = "MLT", UnitDescription = "MILILITRE", IsSystemDefined = true },
                new UOM { UnitCode = "MTR", UnitDescription = "METERS", IsSystemDefined = true },
                new UOM { UnitCode = "MTS", UnitDescription = "METRIC TON", IsSystemDefined = true },
                new UOM { UnitCode = "NOS", UnitDescription = "NUMBERS", IsSystemDefined = true },
                new UOM { UnitCode = "OTH", UnitDescription = "OTHERS", IsSystemDefined = true },
                new UOM { UnitCode = "PAC", UnitDescription = "PACKS", IsSystemDefined = true },
                new UOM { UnitCode = "PCS", UnitDescription = "PIECES", IsSystemDefined = true },
                new UOM { UnitCode = "PRS", UnitDescription = "PAIRS", IsSystemDefined = true },
                new UOM { UnitCode = "QTL", UnitDescription = "QUINTAL", IsSystemDefined = true },
                new UOM { UnitCode = "ROL", UnitDescription = "ROLLS", IsSystemDefined = true },
                new UOM { UnitCode = "SET", UnitDescription = "SETS", IsSystemDefined = true },
                new UOM { UnitCode = "SQF", UnitDescription = "SQUARE FEET", IsSystemDefined = true },
                new UOM { UnitCode = "SQM", UnitDescription = "SQUARE METERS", IsSystemDefined = true },
                new UOM { UnitCode = "SQY", UnitDescription = "SQUARE YARDS", IsSystemDefined = true },
                new UOM { UnitCode = "TBS", UnitDescription = "TABLETS", IsSystemDefined = true },
                new UOM { UnitCode = "TGM", UnitDescription = "TEN GROSS", IsSystemDefined = true },
                new UOM { UnitCode = "THD", UnitDescription = "THOUSANDS", IsSystemDefined = true },
                new UOM { UnitCode = "TON", UnitDescription = "TONNES", IsSystemDefined = true },
                new UOM { UnitCode = "TUB", UnitDescription = "TUBES", IsSystemDefined = true },
                new UOM { UnitCode = "UGS", UnitDescription = "US GALLONS", IsSystemDefined = true },
                new UOM { UnitCode = "UNT", UnitDescription = "UNITS", IsSystemDefined = true },
                new UOM { UnitCode = "YDS", UnitDescription = "YARDS", IsSystemDefined = true },
                new UOM { UnitCode = "MM", UnitDescription = "Mili Meter", IsSystemDefined = true },
                new UOM { UnitCode = "HRS", UnitDescription = "HOURS", IsSystemDefined = true },
                new UOM { UnitCode = "SCM", UnitDescription = "Square Centimeter", IsSystemDefined = true }
            );
        }

    }
}
