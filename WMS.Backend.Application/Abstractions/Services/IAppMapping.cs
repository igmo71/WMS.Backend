namespace WMS.Backend.Application.Abstractions.Services
{
    internal interface IAppMapping<TEntity, TDto>
    {
        TEntity FromDto(TDto dto);
        TDto ToDto(TEntity entity);
    }
}
