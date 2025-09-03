using Dto = WMS.Shared.Models.Documents;

namespace WMS.Backend.Application.Abstractions.Services.Documents
{
    public interface IDocumentDtoService<TDto> : ICommandDtoService<TDto>, IQueryDtoService<TDto, DocumentQuery> where TDto : Dto.Document
    { }
}
