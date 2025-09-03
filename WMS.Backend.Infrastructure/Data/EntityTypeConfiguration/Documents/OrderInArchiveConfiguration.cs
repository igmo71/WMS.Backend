using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Documents
{
    internal class OrderInArchiveConfiguration : IEntityTypeConfiguration<OrderInArchive>
    {
        public void Configure(EntityTypeBuilder<OrderInArchive> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.DateTime).HasConversion(
                dt => DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime(),
                dt => dt.ToLocalTime());
        }
    }
}
