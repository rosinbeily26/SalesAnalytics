namespace SalesAnalytics.Data.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductCode { get; set; } = null!;
        public string Name { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
