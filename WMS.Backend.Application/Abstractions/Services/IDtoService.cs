namespace WMS.Backend.Application.Abstractions.Services
{
    public interface IDtoService { }

    public interface ICommandDtoService<TDto> : IDtoService where TDto : class
    {
        Task<TDto> CreateAsync(TDto dto);
        Task<TDto> UpdateAsync(TDto dto);
        Task DeleteAsync(Guid id);
    }

    public interface IQueryDtoService<TDto, TQuery> : IDtoService
        where TDto : class
        where TQuery : class
    {
        Task<TDto?> GetAsync(Guid id);
        Task<DtoList<TDto>?> GetListAsync(TQuery query);
    }
}
