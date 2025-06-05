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
                new Category { CategoryCode = 1, CategoryName = "RAW MATERIAL", CategoryDesc = "Basic materials used to produce goods, finished products, energy, or intermediate materials." },
                new Category { CategoryCode = 2, CategoryName = "COMPONENT", CategoryDesc = "Individual parts or elements that are combined to form a complete product." },
                new Category { CategoryCode = 3, CategoryName = "ASSEMBLY", CategoryDesc = "The process of combining various components to create a finished product." },
                new Category { CategoryCode = 4, CategoryName = "CUTTING TOOLS", CategoryDesc = "Tools used to remove material from a workpiece to achieve the desired shape, size, and surface finish." },
                new Category { CategoryCode = 5, CategoryName = "GAUGES & INSTRUMENTS", CategoryDesc = "Devices used to make measurements or display dimensional information." },
                new Category { CategoryCode = 6, CategoryName = "FIXTURES", CategoryDesc = "Devices used to securely hold a workpiece in place during manufacturing processes." },
                new Category { CategoryCode = 7, CategoryName = "SUB-ASSEMBLY", CategoryDesc = "A group of components assembled together to form a part of a larger assembly." },
                new Category { CategoryCode = 8, CategoryName = "SEMI-FINISHED GOODS", CategoryDesc = "Goods that have undergone some processing and are used as inputs in the production of finished goods." },
                new Category { CategoryCode = 9, CategoryName = "FINISHED GOODS", CategoryDesc = "Goods that have completed the manufacturing process but have not yet been sold or distributed to the end user." },
                new Category { CategoryCode = 10, CategoryName = "BOUGHTOUT ITEMS", CategoryDesc = "Items purchased from external suppliers rather than manufactured in-house." }
            );
        }

    }
}
