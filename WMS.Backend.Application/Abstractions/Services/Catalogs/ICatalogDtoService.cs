using Dto = WMS.Shared.Models.Catalogs;

namespace WMS.Backend.Application.Abstractions.Services.Catalogs
{
    public interface ICatalogDtoService<TDto> : ICommandDtoService<TDto>, IQueryDtoService<TDto, CatalogQuery> where TDto : Dto.Catalog
    { }
}
