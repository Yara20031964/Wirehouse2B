using Wirehouse2B.Domain.Enums;

namespace Wirehouse2B.Domain.Entities
{
    public class Lot
    {
        public int Id { get; set; }
        public LotStatus status { get; set; }
        public ICollection<Box> Boxes { get; set; } = new List<Box>();

        //public Shipment Shipment { get; set; }
    }
}
