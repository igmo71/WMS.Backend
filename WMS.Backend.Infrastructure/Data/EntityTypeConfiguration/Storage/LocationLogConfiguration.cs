using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Common;
using WMS.Backend.Domain.Models.Storage;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Storage
{
    internal class LocationLogConfiguration : IEntityTypeConfiguration<LocationLog>
    {
        public void Configure(EntityTypeBuilder<LocationLog> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasOne(e => e.Location).WithMany()
                .HasForeignKey(e => e.LocationId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Product).WithMany()
                .HasForeignKey(e => e.ProductId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.User).WithMany()
                .HasForeignKey(e => e.UserId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(e => e.UserId).HasMaxLength(AppSettings.UUID_LENGTH);
            builder.Property(e => e.DateTime).HasConversion(
                dt => DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime(),
                dt => dt.ToLocalTime());
        }
    }
}
