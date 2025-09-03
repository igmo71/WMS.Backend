using System.Text.Json.Serialization;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Domain.Models.Documents
{
    public class OrderOutProduct
    {
        public Guid OrderId { get; set; }
        [JsonIgnore]
        public OrderOut? Order { get; set; }

        public Guid ProductId { get; set; }
        [JsonIgnore]
        public Product? Product { get; set; }

        public double ActualQuantity { get; set; }
        public double PlannedQuantity { get; set; }
    }
}
