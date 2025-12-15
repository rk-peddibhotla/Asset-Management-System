using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API
{
    public class Context : DbContext
    {

        public DbSet<User> Users { get; set; }
        public DbSet<AssetCategory> AssetCategories { get; set; }
        public DbSet<Asset> Assets  { get; set; }
        public DbSet<Order> Orders { get; set; }


        public Context(DbContextOptions<Context> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(new User()
            {
                Id = 1,
                FullName = "Admin",
                Email = "admin@gmail.com",
                MobileNumber = "1234567890",
                AccountStatus = AccountStatus.ACTIVE,
                UserType = UserType.ADMIN,
                Password = "admin1998",
                CreatedOn = new DateTime(2025, 11, 01, 13, 28, 12)
            });

            modelBuilder.Entity<AssetCategory>().HasData(
                new AssetCategory { Id = 1, Category = "IT Equipment", SubCategory = "Laptops" },
                new AssetCategory { Id = 2, Category = "IT Equipment", SubCategory = "Desktops" },
                new AssetCategory { Id = 3, Category = "IT Equipment", SubCategory = "Servers" },
                new AssetCategory { Id = 4, Category = "IT Equipment", SubCategory = "Networking Equipment" },
                new AssetCategory { Id = 5, Category = "Software / Licenses", SubCategory = "Operating Systems" },
                new AssetCategory { Id = 6, Category = "Software / Licenses", SubCategory = "Productivity Software" },
                new AssetCategory { Id = 7, Category = "Office", SubCategory = "Desks" },
                new AssetCategory { Id = 8, Category = "Office", SubCategory = "chairs" });

            modelBuilder.Entity<Asset>().HasData(
                new Asset { Id = 1, AssetCategoryId = 1, Ordered = false, Price = 1200, Manufacturer = "Dell", Name = "Dell XPS 13" },
                new Asset { Id = 2, AssetCategoryId = 1, Ordered = false, Price = 1100, Manufacturer = "HP", Name = "HP Spectre x360" },
                new Asset { Id = 3, AssetCategoryId = 1, Ordered = false, Price = 1000, Manufacturer = "Lenovo", Name = "Lenovo ThinkPad X1" },
                new Asset { Id = 4, AssetCategoryId = 2, Ordered = false, Price = 900, Manufacturer = "Dell", Name = "Dell OptiPlex 7080" },
                new Asset { Id = 5, AssetCategoryId = 2, Ordered = false, Price = 850, Manufacturer = "HP", Name = "HP EliteDesk 800" },
                new Asset { Id = 6, AssetCategoryId = 2, Ordered = false, Price = 950, Manufacturer = "Lenovo", Name = "Lenovo IdeaCentre 5" },
                new Asset { Id = 7, AssetCategoryId = 3, Ordered = false, Price = 5000, Manufacturer = "Dell", Name = "Dell PowerEdge R740" },
                new Asset { Id = 8, AssetCategoryId = 3, Ordered = false, Price = 4800, Manufacturer = "HPE", Name = "HPE ProLiant DL380" },
                new Asset { Id = 9, AssetCategoryId = 3, Ordered = false, Price = 5200, Manufacturer = "Lenovo", Name = "Lenovo ThinkSystem SR650" },


                new Asset { Id = 10, AssetCategoryId = 4, Ordered = false, Price = 1200, Manufacturer = "Cisco", Name = "Cisco Catalyst 9200" },
                new Asset { Id = 11, AssetCategoryId = 4, Ordered = false, Price = 400, Manufacturer = "TP-Link", Name = "TP-Link TL-SG108" },
                new Asset { Id = 12, AssetCategoryId = 4, Ordered = false, Price = 1500, Manufacturer = "Juniper", Name = "Juniper EX4300" },
                new Asset { Id = 13, AssetCategoryId = 5, Ordered = false, Price = 150, Manufacturer = "Microsoft", Name = "Windows 11 Pro" },
                new Asset { Id = 14, AssetCategoryId = 5, Ordered = false, Price = 200, Manufacturer = "Microsoft", Name = "Windows Server 2022" },
                new Asset { Id = 15, AssetCategoryId = 6, Ordered = false, Price = 100, Manufacturer = "Microsoft", Name = "MS Office 365" },
                new Asset { Id = 16, AssetCategoryId = 6, Ordered = false, Price = 120, Manufacturer = "Adobe", Name = "Adobe Acrobat Pro" },
                new Asset { Id = 17, AssetCategoryId = 7, Ordered = false, Price = 300, Manufacturer = "IKEA", Name = "IKEA Bekant Desk" },
                new Asset { Id = 18, AssetCategoryId = 7, Ordered = false, Price = 450, Manufacturer = "Steelcase", Name = "Steelcase Series 1 Desk" },
                new Asset { Id = 19, AssetCategoryId = 8, Ordered = false, Price = 500, Manufacturer = "Herman Miller", Name = "Herman Miller Aeron Chair" },
                new Asset { Id = 20, AssetCategoryId = 8, Ordered = false, Price = 250, Manufacturer = "IKEA", Name = "IKEA Markus Chair" },


                new Asset { Id = 21, AssetCategoryId = 1, Ordered = false, Price = 1300, Manufacturer = "Dell", Name = "Dell Inspiron 15" },
                new Asset { Id = 22, AssetCategoryId = 1, Ordered = false, Price = 1150, Manufacturer = "HP", Name = "HP Envy 13" },
                new Asset { Id = 23, AssetCategoryId = 1, Ordered = false, Price = 1200, Manufacturer = "Lenovo", Name = "Lenovo Yoga 9i" },
                new Asset { Id = 24, AssetCategoryId = 2, Ordered = false, Price = 950, Manufacturer = "Dell", Name = "Dell OptiPlex 5070" },
                new Asset { Id = 25, AssetCategoryId = 2, Ordered = false, Price = 900, Manufacturer = "HP", Name = "HP ProDesk 600" },
                new Asset { Id = 26, AssetCategoryId = 2, Ordered = false, Price = 1000, Manufacturer = "Lenovo", Name = "Lenovo ThinkCentre M90" },
                new Asset { Id = 27, AssetCategoryId = 3, Ordered = false, Price = 5300, Manufacturer = "Dell", Name = "Dell PowerEdge R740xd" },
                new Asset { Id = 28, AssetCategoryId = 3, Ordered = false, Price = 4900, Manufacturer = "HPE", Name = "HPE ProLiant DL360" },
                new Asset { Id = 29, AssetCategoryId = 3, Ordered = false, Price = 5100, Manufacturer = "Lenovo", Name = "Lenovo ThinkSystem SR630" },
                new Asset { Id = 30, AssetCategoryId = 4, Ordered = false, Price = 1400, Manufacturer = "Cisco", Name = "Cisco Catalyst 9300" },


                new Asset { Id = 31, AssetCategoryId = 4, Ordered = false, Price = 450, Manufacturer = "TP-Link", Name = "TP-Link TL-SG105" },
                new Asset { Id = 32, AssetCategoryId = 4, Ordered = false, Price = 1600, Manufacturer = "Juniper", Name = "Juniper EX3400" },
                new Asset { Id = 33, AssetCategoryId = 5, Ordered = false, Price = 180, Manufacturer = "Microsoft", Name = "Windows 10 Pro" },
                new Asset { Id = 34, AssetCategoryId = 5, Ordered = false, Price = 220, Manufacturer = "Microsoft", Name = "Windows Server 2019" },
                new Asset { Id = 35, AssetCategoryId = 6, Ordered = false, Price = 110, Manufacturer = "Microsoft", Name = "MS Office 2019" },
                new Asset { Id = 36, AssetCategoryId = 6, Ordered = false, Price = 130, Manufacturer = "Adobe", Name = "Adobe Photoshop" },
                new Asset { Id = 37, AssetCategoryId = 7, Ordered = false, Price = 320, Manufacturer = "IKEA", Name = "IKEA Linnmon Desk" },
                new Asset { Id = 38, AssetCategoryId = 7, Ordered = false, Price = 470, Manufacturer = "Steelcase", Name = "Steelcase Series 2 Desk" },
                new Asset { Id = 39, AssetCategoryId = 8, Ordered = false, Price = 520, Manufacturer = "Herman Miller", Name = "Herman Miller Sayl Chair" },
                new Asset { Id = 40, AssetCategoryId = 8, Ordered = false, Price = 260, Manufacturer = "IKEA", Name = "IKEA Jarvfjallet Chair" },


                new Asset { Id = 41, AssetCategoryId = 1, Ordered = false, Price = 1250, Manufacturer = "Dell", Name = "Dell Latitude 7420" },
                new Asset { Id = 42, AssetCategoryId = 1, Ordered = false, Price = 1180, Manufacturer = "HP", Name = "HP EliteBook 840" },
                new Asset { Id = 43, AssetCategoryId = 1, Ordered = false, Price = 1220, Manufacturer = "Lenovo", Name = "Lenovo ThinkPad T14" },
                new Asset { Id = 44, AssetCategoryId = 2, Ordered = false, Price = 980, Manufacturer = "Dell", Name = "Dell OptiPlex 3080" },
                new Asset { Id = 45, AssetCategoryId = 2, Ordered = false, Price = 920, Manufacturer = "HP", Name = "HP ProDesk 400" },
                new Asset { Id = 46, AssetCategoryId = 2, Ordered = false, Price = 1020, Manufacturer = "Lenovo", Name = "Lenovo ThinkCentre M70" },
                new Asset { Id = 47, AssetCategoryId = 3, Ordered = false, Price = 5400, Manufacturer = "Dell", Name = "Dell PowerEdge R940" },
                new Asset { Id = 48, AssetCategoryId = 3, Ordered = false, Price = 5000, Manufacturer = "HPE", Name = "HPE ProLiant DL560" },
                new Asset { Id = 49, AssetCategoryId = 3, Ordered = false, Price = 5150, Manufacturer = "Lenovo", Name = "Lenovo ThinkSystem SR650 V2" },
                new Asset { Id = 50, AssetCategoryId = 4, Ordered = false, Price = 1450, Manufacturer = "Cisco", Name = "Cisco Catalyst 9400" },


                new Asset { Id = 51, AssetCategoryId = 4, Ordered = false, Price = 470, Manufacturer = "TP-Link", Name = "TP-Link TL-SG108E" },
                new Asset { Id = 52, AssetCategoryId = 4, Ordered = false, Price = 1650, Manufacturer = "Juniper", Name = "Juniper EX2300" },
                new Asset { Id = 53, AssetCategoryId = 5, Ordered = false, Price = 185, Manufacturer = "Microsoft", Name = "Windows 11 Enterprise" },
                new Asset { Id = 54, AssetCategoryId = 5, Ordered = false, Price = 225, Manufacturer = "Microsoft", Name = "Windows Server 2022 Datacenter" },
                new Asset { Id = 55, AssetCategoryId = 6, Ordered = false, Price = 115, Manufacturer = "Microsoft", Name = "MS Office 2021" },
                new Asset { Id = 56, AssetCategoryId = 6, Ordered = false, Price = 135, Manufacturer = "Adobe", Name = "Adobe Illustrator" },
                new Asset { Id = 57, AssetCategoryId = 7, Ordered = false, Price = 330, Manufacturer = "IKEA", Name = "IKEA Bekant Corner Desk" },
                new Asset { Id = 58, AssetCategoryId = 7, Ordered = false, Price = 480, Manufacturer = "Steelcase", Name = "Steelcase Series 3 Desk" },
                new Asset { Id = 59, AssetCategoryId = 8, Ordered = false, Price = 540, Manufacturer = "Herman Miller", Name = "Herman Miller Embody Chair" });
        }


        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<UserType>().HaveConversion<string>();
            configurationBuilder.Properties<AccountStatus>().HaveConversion<string>();
        }
    }
}
