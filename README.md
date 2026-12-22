# VehicleSalesAndServices
Database Management Systems Final Project

## Folder structure

SQL files are grouped by type (folder) and by module (file name).

```
Database/
  tables/      all_tables.sql   (database + all tables, the single schema file)
  triggers/    vehicles.sql  sales.sql  service.sql
  procedures/  vehicles.sql  sales.sql
  data/        vehicles.sql  sales.sql  service.sql
  tests/       vehicles.sql  sales.sql
WinForms/      C# Windows Forms application
```

| Module   | Owner    | Tables                                                 |
|----------|----------|--------------------------------------------------------|
| vehicles | Person 1 | Brands, Vehicles, PriceChangeLog, DeletedVehicleRecords |
| sales    | Person 2 | Customers, Sales, DeletedCustomerRecords               |
| service  | Person 3 | Employees, Parts, ServiceRecords, ServiceParts         |
| users    | Person 4 | Users                                                  |

## Run order

1. `Database/tables/all_tables.sql`
2. `Database/triggers/vehicles.sql`, `sales.sql`, `service.sql`
3. `Database/procedures/vehicles.sql`, `sales.sql`
4. `Database/data/vehicles.sql`, then `service.sql`, then `sales.sql`
   (sales data needs vehicles and employees, and the sales trigger)
5. `Database/tests/*.sql` (every test is rolled back, data is not changed)
