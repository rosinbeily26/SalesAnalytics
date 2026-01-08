namespace SalesAnalytics.Data.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string CustomerCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Address { get; set; } = null!;
    }
}
