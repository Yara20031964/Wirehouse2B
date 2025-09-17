using System.Text.Json.Serialization;

namespace Wirehouse2B.Domain.Entities
{
    public class Box
    {
        public int id { get; set; }
        public int transferId { get; set; }

        [JsonIgnore]
        public Transfer transfer { get; set; } = null!;

        public ICollection<Item> Items { get; set; } = new List<Item>();
        public int? LotId { get; set; }

        [JsonIgnore]
        public Lot Lot { get; set; }


    }
}
