# Iraq Wholesale Marketplace - B2B MVP

## Overview
A B2B wholesale marketplace tailored for the Iraqi market, initially launching in Al Qurnah, Basra.

### Tech Stack
- **Backend**: ASP.NET Core Web API (C#) with Clean Architecture
- **Database**: PostgreSQL with Entity Framework Core
- **Frontend**: Flutter (cross-platform mobile app)

## Project Structure

```
IraqWholesaleMVP/
└── src/
    ├── IraqWholesale.Domain/          # Domain models and entities
    ├── IraqWholesale.Infrastructure/  # Data access layer (DbContext)
    ├── IraqWholesale.Application/     # DTOs and repository interfaces
    └── IraqWholesale.API/             # Web API controllers and configuration
```

## Database Schema

### Product Table
- Id (Primary Key)
- Name
- Description
- Price (IQD)
- StockQuantity
- ImageUrl
- Category

### Order Table
- Id (Primary Key)
- RetailerName
- RetailerPhone
- RetailerAddress
- TotalAmount (IQD)
- OrderDate
- Status (Pending, Delivered, Cancelled)

### OrderItem Table
- Id (Primary Key)
- OrderId (Foreign Key → Order)
- ProductId (Foreign Key → Product)
- Quantity
- UnitPrice (IQD)

## Setup Instructions

### Prerequisites
1. .NET 8 SDK
2. PostgreSQL 14+
3. NuGet package manager

### Database Setup

1. Install PostgreSQL and create a database:
```sql
CREATE DATABASE iraq_wholesale_db;
```

2. Update the connection string in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=iraq_wholesale_db;Username=postgres;Password=your_password"
}
```

3. Apply migrations (when migrations are added):
```bash
cd src/IraqWholesale.API
dotnet ef database update
```

### Running the API

1. Navigate to the API project:
```bash
cd src/IraqWholesale.API
```

2. Run the application:
```bash
dotnet run
```

3. Access Swagger UI (in development):
```
http://localhost:5000/swagger
```

## API Endpoints

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/category/{category}` - Get products by category

### Orders
- `POST /api/orders` - Create a new order (Cash on Delivery)
- `GET /api/orders/{id}` - Get order by ID
- `GET /api/orders` - Get all orders

### Health Check
- `GET /health` - API health status

## Example: Creating an Order

```json
POST /api/orders
Content-Type: application/json

{
  "retailerName": "Ahmed's Shop",
  "retailerPhone": "+964 780 123 4567",
  "retailerAddress": "Al Qurnah Markets, Shop #15",
  "items": [
    {
      "productId": 1,
      "quantity": 10
    },
    {
      "productId": 3,
      "quantity": 5
    }
  ]
}
```

## Concurrency Handling

The API implements optimistic concurrency control for stock management:
- Stock is validated before order creation
- Stock is decreased after order is saved
- If concurrent orders attempt to exceed stock, the later requests will fail gracefully

## Offline-First Support

The mobile app should:
1. Cache the full product catalog locally on first load
2. Use cached data when offline
3. Sync orders when connectivity is restored

## Next Steps

After completing Step 1 (Backend Setup & DB Schema), proceed to:
- Step 2: Implement Core API Endpoints with concurrency handling ✓ (Included in this step)
- Step 3: Set up Flutter app architecture
- Step 4: Implement offline caching in Flutter
- Step 5: Build UI components

## License
Proprietary - Iraq Wholesale Marketplace
