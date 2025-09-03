using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Application.Abstractions.Services.Documents
{
    public interface IDocumentService<TEntity> : ICommandService<TEntity>, IQueryService<TEntity, DocumentQuery> where TEntity : Document
    { }
}
