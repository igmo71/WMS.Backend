namespace WMS.Shared.Models.Catalogs
{
    public class Zone : Catalog
    {
        public string? Code { get; set; }
        public Guid WarehouseId { get; set; }
    }
}
