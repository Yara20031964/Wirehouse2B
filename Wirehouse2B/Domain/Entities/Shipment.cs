namespace Wirehouse2B.Domain.Entities
{
    public class Shipment
    {
        public int id { get; set; }
        public ICollection<Lot> Lots { get; set; } = new List<Lot>();
    }
}
