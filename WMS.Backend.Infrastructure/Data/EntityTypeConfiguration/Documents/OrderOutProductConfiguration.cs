using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Infrastructure.Data.EntityTypeConfiguration.Documents
{
    internal class OrderOutProductConfiguration : IEntityTypeConfiguration<OrderOutProduct>
    {
        public void Configure(EntityTypeBuilder<OrderOutProduct> builder)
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
