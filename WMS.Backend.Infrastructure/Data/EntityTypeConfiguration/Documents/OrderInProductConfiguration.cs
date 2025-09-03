using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Documents
{
    internal class OrderInProductConfiguration : IEntityTypeConfiguration<OrderInProduct>
    {
        public void Configure(EntityTypeBuilder<OrderInProduct> builder)
        {
            builder.HasKey(e => new { e.OrderId, e.ProductId });
            builder.HasOne(e => e.Order).WithMany(e => e.Products)
                .HasForeignKey(e => e.OrderId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(e => e.Product).WithMany()
                .HasForeignKey(e => e.ProductId).HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
