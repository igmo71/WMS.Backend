using WMS.Backend.Application.Abstractions.Services.Documents;
using WMS.Backend.Domain.Models.Documents;

namespace WMS.Backend.Application.Abstractions.Repositories
{
    public interface IDocumentRepository<TEntity> : ICommandRepository<TEntity>, IQueryRepository<TEntity, DocumentQuery> where TEntity : Document
    { }
}
