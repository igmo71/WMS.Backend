using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Catalogs
{
    internal class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).HasMaxLength(AppSettings.NAME_MAX_LENGTH);
            builder.Property(e => e.Address).HasMaxLength(AppSettings.DESCRIPTION_MAX_LENGTH);
        }
    }
}
