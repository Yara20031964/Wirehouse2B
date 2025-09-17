using System.Text.Json.Serialization;
using Wirehouse2B.Domain.Enums;

namespace Wirehouse2B.Domain.Entities
{
    public class Picking
    {
        public int Id { get; set; }
        public int warehouseId  { get; set; }
        public string description { get; set; }
        public DateTime date { get; set; } = DateTime.Now;

        public PickingStatus status { get; set; }

        [JsonIgnore]
        public Transfer Transfer { get; set; }

        //public Warehouse Warehouse { get; set; }

        //public ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();
    }
}
