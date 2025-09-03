namespace WMS.Backend.Application.Abstractions.Services
{
    public class DtoList<TDto>
    {
        public List<TDto>? Collection { get; set; }
        public int Total { get; set; }
    }
}
