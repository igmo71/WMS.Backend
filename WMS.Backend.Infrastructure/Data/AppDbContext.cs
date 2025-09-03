using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WMS.Backend.Domain.Models;
using WMS.Backend.Domain.Models.Catalogs;
using WMS.Backend.Domain.Models.Documents;
using WMS.Backend.Domain.Models.Storage;
using WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Catalogs;
using WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Documents;
using WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Storage;

namespace WMS.Backend.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
    {
        #region Catalogs

        public required DbSet<Product> Products { get; set; }
        public required DbSet<StorageLocation> StorageLocations { get; set; }
        public required DbSet<StorageLocationType> StorageLocationTypes { get; set; }
        public required DbSet<Warehouse> Warehouses { get; set; }
        public required DbSet<Zone> Zones { get; set; }

        #endregion

        #region Documents

        public required DbSet<OrderIn> OrdersIn { get; set; }
        public required DbSet<OrderInArchive> OrdersInArchive { get; set; }
        public required DbSet<OrderInProduct> OrderInProducts { get; set; }

        public required DbSet<OrderOut> OrdersOut { get; set; }
        public required DbSet<OrderOutArchive> OrdersOutArchive { get; set; }
        public required DbSet<OrderOutProduct> OrderOutProducts { get; set; }

        #endregion

        #region Storage

        public required DbSet<InventoryItem> InventoryItems { get; set; }
        public required DbSet<LocationLog> LocationLogs { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Catalogs

            modelBuilder.ApplyConfiguration(new ProductConfiguration());

            modelBuilder.ApplyConfiguration(new StorageLocationConfiguration());

            modelBuilder.ApplyConfiguration(new StorageLocationTypeConfiguration());

            modelBuilder.ApplyConfiguration(new WarehouseConfiguration());

            modelBuilder.ApplyConfiguration(new ZoneConfiguration());

            #endregion

            #region Documents

            modelBuilder.ApplyConfiguration(new OrderInConfiguration());

            modelBuilder.ApplyConfiguration(new OrderInArchiveConfiguration());

            modelBuilder.ApplyConfiguration(new OrderInProductConfiguration());

            modelBuilder.ApplyConfiguration(new OrderOutConfiguration());

            modelBuilder.ApplyConfiguration(new OrderOutArchiveConfiguration());

            modelBuilder.ApplyConfiguration(new OrderOutProductConfiguration());

            #endregion

            #region Storage

            modelBuilder.ApplyConfiguration(new InventoryItemConfiguration());

            modelBuilder.ApplyConfiguration(new LocationLogConfiguration());

            #endregion
        }
    }
}
