# Iraq Wholesale API

A first pass at ordering stock for small shops in Al Qurnah, Basra. A retailer can browse products by category and place a cash-on-delivery order. Prices are in Iraqi dinars.

The backend is here. The Flutter app mentioned in the [project notes](IraqWholesaleMVP/README.md) is still a plan.

## Run the API

You'll need .NET 8 and PostgreSQL. Set `ConnectionStrings__DefaultConnection` to your local database connection string, then run

```sh
cd IraqWholesaleMVP/src/IraqWholesale.API
dotnet run --environment Development
```

Open `/swagger` at the address printed in the terminal. Try `GET /health` first. The product and order routes need a database with the [schema](IraqWholesaleMVP/src/IraqWholesale.Infrastructure/Data/WholesaleDbContext.cs) in place. There are no migrations checked in yet.
