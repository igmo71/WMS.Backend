namespace WMS.Backend.Domain.Models
{
    internal interface IHasId<T>
    {
        T Id { get; set; }
    }
}
