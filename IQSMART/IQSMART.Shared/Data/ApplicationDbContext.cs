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
        }

    }
}
