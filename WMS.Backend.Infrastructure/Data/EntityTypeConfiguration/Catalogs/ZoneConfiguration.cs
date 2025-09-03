using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Catalogs
{
    internal class ZoneConfiguration : IEntityTypeConfiguration<Zone>
    {
        public void Configure(EntityTypeBuilder<Zone> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).HasMaxLength(AppSettings.NAME_MAX_LENGTH);
            builder.HasOne(e => e.Warehouse).WithMany(e => e.Zones)
                .HasForeignKey(e => e.WarehouseId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
