/* ============================================================
   tests/vehicles.sql  -  Person 1 (Vehicle module) tests
   Run each test block separately (select it, then F5).
   Every test is wrapped in BEGIN TRAN ... ROLLBACK, so your data is not changed.
   The tests pick an UNSOLD vehicle automatically, so they keep working
   after other team members load their sample sales data.
   Run AFTER the schema, data, triggers and procedure files.
   ============================================================ */
USE VehicleSalesAndServices;
GO

------------------------------------------------------------
-- TEST 1: Update a price -> a row must appear in PriceChangeLog
------------------------------------------------------------
BEGIN TRAN;
    DECLARE @v INT = (SELECT TOP 1 VehicleID FROM dbo.Vehicles ORDER BY VehicleID);

    UPDATE dbo.Vehicles SET ListPrice = ListPrice + 50000 WHERE VehicleID = @v;
    SELECT * FROM dbo.PriceChangeLog;          -- expected: 1 row (old and new price)

    -- Same price again: nothing must be logged
    UPDATE dbo.Vehicles SET ListPrice = ListPrice WHERE VehicleID = @v;
    SELECT COUNT(*) AS LogCount_StillOne FROM dbo.PriceChangeLog;
ROLLBACK;
GO

------------------------------------------------------------
-- TEST 2: Delete a SOLD vehicle -> must fail with an error
-- (a temporary employee, customer and sale are created, then rolled back)
------------------------------------------------------------
BEGIN TRAN;
    DECLARE @v INT, @e INT, @c INT;

    -- pick a vehicle that has no sale yet
    SET @v = (SELECT TOP 1 v.VehicleID FROM dbo.Vehicles v
              WHERE NOT EXISTS (SELECT 1 FROM dbo.Sales s WHERE s.VehicleID = v.VehicleID)
              ORDER BY v.VehicleID);

    INSERT INTO dbo.Employees (FirstName, LastName, Position)
    VALUES (N'Test', N'Employee', N'Sales');   -- only Sales staff can sell (trg_Sales_Insert)
    SET @e = SCOPE_IDENTITY();

    INSERT INTO dbo.Customers (FirstName, LastName)
    VALUES (N'Test', N'Customer');
    SET @c = SCOPE_IDENTITY();

    -- make the vehicle "sold"
    INSERT INTO dbo.Sales (CustomerID, VehicleID, EmployeeID, SalePrice, PaymentType)
    VALUES (@c, @v, @e, 870000, N'Cash');

    BEGIN TRY
        DELETE FROM dbo.Vehicles WHERE VehicleID = @v;
        PRINT N'ERROR: the delete should have been blocked!';
    END TRY
    BEGIN CATCH
        PRINT ERROR_MESSAGE();                 -- expected: A sold vehicle cannot be deleted.
    END CATCH;

    SELECT COUNT(*) AS Vehicle_StillExists FROM dbo.Vehicles WHERE VehicleID = @v;   -- expected: 1
ROLLBACK;
GO

------------------------------------------------------------
-- TEST 3: Delete an UNSOLD vehicle -> must be copied to DeletedVehicleRecords
------------------------------------------------------------
BEGIN TRAN;
    DECLARE @v INT = (SELECT TOP 1 v.VehicleID FROM dbo.Vehicles v
                      WHERE NOT EXISTS (SELECT 1 FROM dbo.Sales s WHERE s.VehicleID = v.VehicleID)
                      AND NOT EXISTS (SELECT 1 FROM dbo.ServiceRecords r WHERE r.VehicleID = v.VehicleID)
                      ORDER BY v.VehicleID DESC);
                      

    DELETE FROM dbo.Vehicles WHERE VehicleID = @v;

    SELECT * FROM dbo.Vehicles WHERE VehicleID = @v;                  -- expected: empty
    SELECT * FROM dbo.DeletedVehicleRecords WHERE VehicleID = @v;     -- expected: 1 row, DeletedBy filled
ROLLBACK;
GO

------------------------------------------------------------
-- TEST 4: Stored procedure sp_SearchVehicle (Report 1)
-- (sold vehicles are not listed, so counts can be lower once sales data exists)
------------------------------------------------------------
EXEC dbo.sp_SearchVehicle;                                -- all in-stock vehicles
EXEC dbo.sp_SearchVehicle @Brand = N'Toy';                -- Toyota vehicles
EXEC dbo.sp_SearchVehicle @Model = N'Tipo';               -- Tipo, Tipo Cross
EXEC dbo.sp_SearchVehicle @Brand = N'Ford', @Model = N'Fo';  -- Focus
GO