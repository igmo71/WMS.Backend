using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Catalogs
{
    internal class StorageLocationTypeConfiguration : IEntityTypeConfiguration<StorageLocationType>
    {
        public void Configure(EntityTypeBuilder<StorageLocationType> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).HasMaxLength(AppSettings.NAME_MAX_LENGTH);
            builder.Property(e => e.Description).HasMaxLength(AppSettings.DESCRIPTION_MAX_LENGTH);
        }
    }
}
