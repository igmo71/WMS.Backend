using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Documents;
using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.Application.Services.Documents.OrderOutServices
{
    internal class OrderOutMapping : IAppMapping<OrderOut, Dto.OrderOut>
    {
        public OrderOut FromDto(Dto.OrderOut dto)
        {
            return new OrderOut
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                Name = dto.Name,
                Number = dto.Number,
                DateTime = dto.DateTime,
                Status = (DocumentStatus)dto.Status,
                WarehouseId = dto.WarehouseId,
                Products = dto.Products?
                    .Select(p => new OrderOutProduct
                    {
                        OrderId = dto.Id,
                        ProductId = p.ProductId,
                        ActualQuantity = p.ActualQuantity,
                        PlannedQuantity = p.PlannedQuantity,
                    })
                    .ToList()
            };
        }

        public Dto.OrderOut ToDto(OrderOut entity)
        {
            return new Dto.OrderOut
            {
                Id = entity.Id,
                DataVersion = entity.DataVersion,
                Name = entity.Name,
                Number = entity.Number,
                DateTime = entity.DateTime,
                Status = (Dto.DocumentStatus)entity.Status,
                WarehouseId = entity.WarehouseId,
                Products = entity.Products?
                    .Select(p => new Dto.OrderOut.OrderOutProduct
                    {
                        ProductId = p.ProductId,
                        ActualQuantity = p.ActualQuantity,
                        PlannedQuantity = p.PlannedQuantity,
                    })
                    .ToList()
            };
        }
    }
}
