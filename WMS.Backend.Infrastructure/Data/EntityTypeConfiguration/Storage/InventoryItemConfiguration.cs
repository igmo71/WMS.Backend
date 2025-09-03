using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Storage
{
    internal class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
    {
        public void Configure(EntityTypeBuilder<InventoryItem> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Batch).HasMaxLength(AppSettings.NUMBER_MAX_LENGTH);
            builder.HasOne(e => e.Location).WithMany()
                .HasForeignKey(e => e.LocationId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Product).WithMany()
                .HasForeignKey(e => e.ProductId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(e => e.ExpiryDate).HasConversion(
                dt => DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime(),
                dt => dt.ToLocalTime());

        }
    }
}
