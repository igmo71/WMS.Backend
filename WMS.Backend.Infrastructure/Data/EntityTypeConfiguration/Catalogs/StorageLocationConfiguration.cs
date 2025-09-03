using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Catalogs
{
    internal class StorageLocationConfiguration : IEntityTypeConfiguration<StorageLocation>
    {
        public void Configure(EntityTypeBuilder<StorageLocation> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).HasMaxLength(AppSettings.NAME_MAX_LENGTH);
            builder.Property(e => e.Code).HasMaxLength(AppSettings.NUMBER_MAX_LENGTH);
            builder.Property(e => e.LastInventoryDate).HasConversion(
                dt => DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime(),
                dt => dt.ToLocalTime());
            builder.HasOne(e => e.Type).WithMany(e => e.StorageLocations)
                .HasForeignKey(e => e.TypeId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Zone).WithMany(e => e.StorageLocations)
                .HasForeignKey(e => e.ZoneId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
