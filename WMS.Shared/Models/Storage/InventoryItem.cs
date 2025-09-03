namespace WMS.Shared.Models.Storage
{
    public class InventoryItem : EntityBase
    {
        public Guid LocationId { get; set; }
        public Guid ProductId { get; set; }
        public double Quantity { get; set; }
        public string? Batch { get; set; }
        public InventoryItemStatus Status { get; set; }
        public DateTime ExpiryDate { get; set; }
    }

    public enum InventoryItemStatus
    {
        Unknown = 0,
        Available, // Доступен
        Reserved, // Зарезервvирован
        Defective // Брак
    }
}
