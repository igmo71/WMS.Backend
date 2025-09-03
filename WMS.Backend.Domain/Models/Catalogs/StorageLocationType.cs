namespace WMS.Backend.Domain.Models.Catalogs
{
    public class StorageLocationType : Catalog
    {
        public string? Description { get; set; }

        public List<StorageLocation>? StorageLocations { get; set; }
    }
}
