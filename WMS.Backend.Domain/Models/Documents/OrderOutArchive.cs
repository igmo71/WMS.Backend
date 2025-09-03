namespace WMS.Backend.Domain.Models.Documents
{
    public class OrderOutArchive : EntityArchive<OrderOut>
    {
        public OrderOutArchive()
        { }

        public OrderOutArchive(OrderOut order, EntityArchiveOperation operation)
            : base(order, operation)
        { }
    }
}
