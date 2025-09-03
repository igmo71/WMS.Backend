namespace WMS.Backend.Domain.Models
{
    public abstract class EntityBase : IHasId<Guid>, IHasDataVersion
    {
        public Guid Id { get; set; }
        public long DataVersion { get; set; }
    }
}
