namespace WMS.Shared.Models.Documents
{
    public abstract class Document : EntityBase
    {
        public string? Name { get; set; }
        public string? Number { get; set; }
        public DateTime DateTime { get; set; }
        public DocumentStatus Status { get; set; }
        public Guid WarehouseId { get; set; }
    }

    public enum DocumentStatus
    {
        Pending,
        InProgress,
        Completed
    }
}
