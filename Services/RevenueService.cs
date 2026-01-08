using SalesAnalytics.Data;

namespace SalesAnalytics.Services
{
    public class RevenueService
    {
        private readonly ApplicationDbContext _db;

        public RevenueService(ApplicationDbContext db)
        {
            _db = db;
        }

        public decimal GetTotalRevenue(DateTime from, DateTime to)
        {
            return _db.OrderItems
                .Where(x => x.Order.DateOfSale >= from && x.Order.DateOfSale <= to)
                .Sum(x => x.Quantity * x.UnitPrice * (1 - x.Discount));
        }

        public object RevenueByCategory(DateTime from, DateTime to)
        {
            return _db.OrderItems
                .Where(x => x.Order.DateOfSale >= from && x.Order.DateOfSale <= to)
                .GroupBy(x => x.Product.Category.Name)
                .Select(g => new
                {
                    Category = g.Key,
                    Revenue = g.Sum(x => x.Quantity * x.UnitPrice * (1 - x.Discount))
                })
                .ToList();
        }
    }

}
