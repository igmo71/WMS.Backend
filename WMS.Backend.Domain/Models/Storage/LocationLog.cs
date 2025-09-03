using System.Text.Json.Serialization;
using WMS.Backend.Domain.Models.Catalogs;

namespace WMS.Backend.Domain.Models.Storage
{
    public class LocationLog : EntityBase
    {
        public Guid LocationId { get; set; }

        [JsonIgnore]
        public StorageLocation? Location { get; set; }


        public Guid ProductId { get; set; }
        [JsonIgnore]
        public Product? Product { get; set; }


        public LocationOperation Operation { get; set; }

        public double Quantity { get; set; }


        public string? UserId { get; set; }

        [JsonIgnore]
        public AppUser? User { get; set; }


        public DateTime DateTime { get; set; }
    }
}
