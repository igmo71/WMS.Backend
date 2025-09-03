using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Catalogs;
using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Services.Catalogs.ProductServices
{
    internal class ProductMapping : IAppMapping<Product, Dto.Product>
    {
        public Product FromDto(Dto.Product dto)
        {
            return new Product
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                Name = dto.Name
            };
        }

        public Dto.Product ToDto(Product entity)
        {
            return new Dto.Product
            {
                Id = entity.Id,
                DataVersion = entity.DataVersion,
                Name = entity.Name
            };
        }
    }
}
