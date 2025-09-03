namespace WMS.Shared.Models.Catalogs
{
    public class StorageLocation : Catalog
    {
        public string? Code { get; set; }
        public Guid TypeId { get; set; }
        public Guid? ZoneId { get; set; }
        public LocationCoordinates Coordinates { get; set; } = new(0, 0);
        public LocationDimension Dimension { get; set; } = new(0, 0, 0, 0);
        public StorageLocationStatus Status { get; set; }        
        public bool IsPickable { get; set; }        
        public DateTime LastInventoryDate { get; set; }
    }

    public enum StorageLocationStatus
    {
        Unknown = 0,
        Available, // Свободна
        Busy, // Занята
        Blocked // Заблокирована
    }
}
