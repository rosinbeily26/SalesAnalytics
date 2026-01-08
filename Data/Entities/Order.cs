namespace SalesAnalytics.Data.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderCode { get; set; } = null!;
        public DateTime DateOfSale { get; set; }
        public decimal ShippingCost { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int RegionId { get; set; }
        public Region Region { get; set; } = null!;
    }
}
