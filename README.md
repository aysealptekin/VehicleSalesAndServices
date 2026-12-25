# VehicleSalesAndServices
Database Management Systems Final Project

## Folder structure

SQL files are grouped by type (folder) and by module (file name).

```
Database/
  tables/      all_tables.sql   (database + all tables, the single schema file)
  triggers/    vehicles.sql  sales.sql  service.sql
  procedures/  vehicles.sql  sales.sql  service.sql  users.sql
  data/        vehicles.sql  sales.sql  service.sql  service_records.sql  users.sql
  tests/       vehicles.sql  sales.sql  service.sql  users.sql
WinForms/      C# Windows Forms application
Docs/          ER diagram, database schema and project report
```

| Module   | Owner    | Tables                                                 |
|----------|----------|--------------------------------------------------------|
| vehicles | Person 1 | Brands, Vehicles, PriceChangeLog, DeletedVehicleRecords |
| sales    | Person 2 | Customers, Sales, DeletedCustomerRecords, DeletedSalesRecords |
| service  | Person 3 | Employees, Parts, ServiceRecords, ServiceParts         |
| users    | Person 4 | Users                                                  |

## Run order

1. `Database/tables/all_tables.sql`
2. `Database/triggers/vehicles.sql`, `sales.sql`, `service.sql`
3. `Database/procedures/vehicles.sql`, `sales.sql`, `service.sql`, `users.sql`
4. `Database/data/` in this order:
   1. `vehicles.sql` (brands, vehicles)
   2. `service.sql` (employees, parts)
   3. `sales.sql` (customers, sales: needs vehicles + employees)
   4. `service_records.sql` (services: needs the vehicle owners from sales)
   5. `users.sql` (Admin + sample users: needs employees)
5. `Database/tests/*.sql` (every test is rolled back, data is not changed)

## Reports

| # | Procedure                    | Module   |
|---|------------------------------|----------|
| 1 | `sp_SearchVehicle`           | vehicles |
| 2 | `sp_SearchCustomer`          | sales    |
| 3 | `sp_MonthlySales`            | sales    |
| 4 | `sp_VehicleServiceHistory`   | service  |
| 5 | `sp_MonthlyServiceRevenue`   | service  |

## Triggers

| Trigger | Type | What it does |
|---------|------|--------------|
| `trg_Sales_Insert` | FOR INSERT | Only Sales staff can sell; vehicle becomes Sold |
| `trg_Sales_Delete` | INSTEAD OF DELETE | Archives the sale; vehicle becomes InStock |
| `trg_Customers_Delete` | INSTEAD OF DELETE | Checks and archives the customer |
| `trg_Vehicles_PriceUpdate` | FOR UPDATE | Writes price changes to PriceChangeLog |
| `trg_Vehicles_Delete` | INSTEAD OF DELETE | Checks and archives the vehicle |
| `trg_ServiceParts_Insert` | AFTER INSERT | Checks and decreases the stock |
| `trg_ServiceParts_Delete` | AFTER DELETE | Gives the stock back |

## Run the application

1. Change the server name in `WinForms/App.config` for your computer (do not commit this change).
2. Open `WinForms/AracSatisServis.sln` in Visual Studio and start it.
3. `Database/data/sample_vehicles.csv` can be used to try the CSV import. One row has an existing VIN and is skipped on purpose.

## Sample logins

| Username | Password | Role  | Permissions          |
|----------|----------|-------|----------------------|
| Admin    | admin123 | Admin | all                  |
| ahmet    | sales123 | Sales | read, insert, update |
| can      | tech123  | Tech  | read                 |
