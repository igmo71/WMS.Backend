using System.Text.Json.Serialization;

namespace WMS.Backend.Domain.Models.Catalogs
{
    public class StorageLocation : Catalog
    {
        public string? Code { get; set; }

        public Guid TypeId { get; set; }

        [JsonIgnore]
        public StorageLocationType? Type { get; set; }

        public LocationCoordinates Coordinates { get; set; } = new(0, 0);

        public LocationDimension Dimension { get; set; } = new(0, 0, 0, 0);

        public Guid? ZoneId { get; set; }

        [JsonIgnore]
        public Zone? Zone { get; set; }

        public StorageLocationStatus Status { get; set; }

        public bool IsPickable { get; set; }

        public DateTime LastInventoryDate { get; set; }

        public bool CanStore() => Status == StorageLocationStatus.Available;
        
        public bool CanPick() => IsPickable && Status == StorageLocationStatus.Available;

        public bool CanFitItem(double height, double width, double depth, double weight)
            => Dimension.CanFit(height, width, depth, weight);

        public double DistanceTo(StorageLocation other) => Coordinates.DistanceTo(other.Coordinates);

    }
}
