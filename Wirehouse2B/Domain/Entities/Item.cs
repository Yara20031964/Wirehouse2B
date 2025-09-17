namespace Wirehouse2B.Domain.Entities
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int quantityReq { get; set; }
        public int quantityScanned { get; set; }
        public string barcode { get; set; }

        //public Transfer Transfer { get; set; }

        public int TransferId { get; set; }

        //public ICollection<Box> Boxes { get; set; } = new List<Box>();
    }
}
