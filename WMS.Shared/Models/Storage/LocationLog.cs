namespace WMS.Shared.Models.Storage
{
    public class LocationLog : EntityBase
    {
        public Guid LocationId { get; set; }
        public Guid ProductId { get; set; }
        public LocationOperation Operation { get; set; }
        public double Quantity { get; set; }
        public string? UserId { get; set; }
        public DateTime DateTime { get; set; }
    }

    public enum LocationOperation
    {
        Receipt = 1, // Поступление
        Expense = -1 // Расход
    }
}
