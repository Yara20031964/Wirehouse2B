using System.Text.Json.Serialization;
using Wirehouse2B.Domain.Enums;

namespace Wirehouse2B.Domain.Entities
{
    public class Transfer
    {
        public int id { get; set; }
        public int WarehouseId { get; set; } 
        public int pickingId { get; set; }

        public TransferStatus status { get; set; }

        [JsonIgnore]
        public Picking picking { get; set; }

        public ICollection<Item> Items { get; set; } = new List<Item>();

        public ICollection<Box> Boxes { get; set; } = new List<Box>();
    }
}
