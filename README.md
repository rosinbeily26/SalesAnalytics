 Sales Analytics Backend API


 Tech Stack

- Backend: ASP.NET Core Web API ( .NET 8)
- ORM: Entity Framework Core
- Database: SQL Server -> LocalDB
- CSV Parsing: CsvHelper
- API Documentation: Swagger



Project Structure

SalesAnalytics  
│  
├── SalesAnalytics.Api  
│   ├── Controllers  
│   │   ├── RevenueController.cs  
│   │   └── RefreshController.cs  
│   ├── Data  
│   │   ├── ApplicationDbContext.cs  
│   │   └── Entities  
│   ├── Services  
│   │   ├── CsvImportService.cs  
│   │   └── RevenueService.cs  
│   ├── Program.cs  
│   └── appsettings.json  
│  
└── README.md  



 Database Design (Normalization)

The database is normalized to reduce redundancy and maintain data integrity.

 Tables:
- Customers
- Products
- Categories
- Regions
- Orders
- OrderItems
- RefreshLogs

 Relationships:
- One Customer → Many Orders
- One Order → Many OrderItems
- One Product → Many OrderItems
- One Category → Many Products
- One Region → Many Orders


