using WMS.Backend.Application.Abstractions.Services;
using WMS.Backend.Domain.Models.Documents;
using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.Application.Services.Documents.OrderInServices
{
    internal class OrderInMapping : IAppMapping<OrderIn, Dto.OrderIn>
    {
        public OrderIn FromDto(Dto.OrderIn dto)
        {
            return new OrderIn
            {
                Id = dto.Id,
                DataVersion = dto.DataVersion,
                Name = dto.Name,
                Number = dto.Number,
                DateTime = dto.DateTime,
                Status = (DocumentStatus)dto.Status,
                WarehouseId = dto.WarehouseId,
                Products = dto.Products?
                    .Select(p => new OrderInProduct
                    {
                        OrderId = dto.Id,
                        ProductId = p.ProductId,
                        ActualQuantity = p.ActualQuantity,
                        PlannedQuantity = p.PlannedQuantity,
                    })
                    .ToList()
            };
        }

        public Dto.OrderIn ToDto(OrderIn entity)
        {
            return new Dto.OrderIn
            {
                Id = entity.Id,
                DataVersion = entity.DataVersion,
                Name = entity.Name,
                Number = entity.Number,
                DateTime = entity.DateTime,
                Status = (Dto.DocumentStatus)entity.Status,
                WarehouseId = entity.WarehouseId,
                Products = entity.Products?
                    .Select(p => new Dto.OrderIn.OrderInProduct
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
