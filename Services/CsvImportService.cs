using CsvHelper;
using SalesAnalytics.Data;
using SalesAnalytics.Data.Entities;
using System.Globalization;

public class CsvImportService
{
    private readonly ApplicationDbContext _db;

    public CsvImportService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task ImportAsync(string path)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var records = csv.GetRecords<dynamic>();

        foreach (var r in records)
        {
            string categoryName = ((string?)r.Category ?? "Unknown").Trim();
            string regionName = ((string?)r.Region ?? "Unknown").Trim();
            string productCode = (string)r.Product_ID;
            string customerCode = (string)r.Customer_ID;
            string orderCode = (string)r.Order_ID;

            var category = _db.Categories.FirstOrDefault(x => x.Name == categoryName)
                ?? _db.Categories.Add(new Category { Name = categoryName }).Entity;

            var product = _db.Products.FirstOrDefault(x => x.ProductCode == productCode)
                ?? _db.Products.Add(new Product
                {
                    ProductCode = productCode,
                    Name = (string)r.Product_Name,
                    Category = category
                }).Entity;

            var customer = _db.Customers.FirstOrDefault(x => x.CustomerCode == customerCode)
                ?? _db.Customers.Add(new Customer
                {
                    CustomerCode = customerCode,
                    Name = (string)r.Customer_Name,
                    Email = (string)r.Customer_Email,
                    Address = (string)r.Customer_Address
                }).Entity;

            var region = _db.Regions.FirstOrDefault(x => x.Name == regionName)
                ?? _db.Regions.Add(new Region { Name = regionName }).Entity;

            var order = _db.Orders.FirstOrDefault(x => x.OrderCode == orderCode)
                ?? _db.Orders.Add(new Order
                {
                    OrderCode = orderCode,
                    Customer = customer,
                    Region = region,
                    DateOfSale = DateTime.Parse((string)r.Date_of_Sale),
                    ShippingCost = decimal.Parse((string)r.Shipping_Cost)
                }).Entity;

            _db.OrderItems.Add(new OrderItem
            {
                Order = order,
                Product = product,
                Quantity = int.Parse((string)r.Quantity_Sold),
                UnitPrice = decimal.Parse((string)r.Unit_Price),
                Discount = decimal.Parse((string)r.Discount)
            });
        }

        await _db.SaveChangesAsync();
    }
}
