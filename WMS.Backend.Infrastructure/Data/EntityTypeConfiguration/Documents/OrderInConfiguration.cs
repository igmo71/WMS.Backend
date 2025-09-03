using Microsoft.EntityFrameworkCore;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Documents
{
    internal class OrderInConfiguration : IEntityTypeConfiguration<OrderIn>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<OrderIn> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Number).HasMaxLength(AppSettings.NUMBER_MAX_LENGTH);
            builder.Property(e => e.Name).HasMaxLength(AppSettings.NAME_MAX_LENGTH);
            builder.Property(e => e.DateTime).HasConversion(
                dt => DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime(),
                dt => dt.ToLocalTime());
            builder.HasOne(e => e.Warehouse).WithMany()
                .HasForeignKey(e => e.WarehouseId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
