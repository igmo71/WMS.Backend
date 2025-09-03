using System.Text.Json.Serialization;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Domain.Models.Documents
{
    public abstract class Document : EntityBase
    {
        public string? Name { get; set; }
        public string? Number { get; set; }
        public DateTime DateTime { get; set; }
        public DocumentStatus Status { get; set; }

        public Guid WarehouseId { get; set; }
        [JsonIgnore]
        public Warehouse? Warehouse { get; set; }
    }
}
