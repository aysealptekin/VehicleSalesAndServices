/* =====================================================================
   MODULE : Sales (Customers + Sales)
   FILE   : Database/tests/sales.sql
   PURPOSE: Shows that the triggers and procedures work.
   SAFE   : Every test runs in its OWN transaction and is ROLLED BACK,
            so the database is not changed. Run it as many times as
            you want. Read the results in the Messages and Results tabs.
   WHY ONE TRANSACTION PER TEST?
            When a trigger raises an error, SQL Server marks the whole
            transaction as "doomed" (cannot be committed, no more
            writes). A new transaction is needed for the next test.
   ===================================================================== */

USE VehicleSalesAndServices;
GO

SET NOCOUNT ON;

-- Test inputs (read once, before any test changes data)
DECLARE @VehicleID  INT = (SELECT TOP 1 VehicleID  FROM dbo.Vehicles  WHERE Status = 'InStock'    ORDER BY VehicleID);
DECLARE @SalesEmpID INT = (SELECT TOP 1 EmployeeID FROM dbo.Employees WHERE Position = 'Sales'      ORDER BY EmployeeID);
DECLARE @TechEmpID  INT = (SELECT TOP 1 EmployeeID FROM dbo.Employees WHERE Position = 'Technician' ORDER BY EmployeeID);
DECLARE @HasSaleID  INT = (SELECT TOP 1 CustomerID FROM dbo.Sales ORDER BY CustomerID);
DECLARE @FreeCustID INT = (SELECT TOP 1 c.CustomerID FROM dbo.Customers c
                           WHERE NOT EXISTS (SELECT 1 FROM dbo.Sales s          WHERE s.CustomerID = c.CustomerID)
                             AND NOT EXISTS (SELECT 1 FROM dbo.ServiceRecords r WHERE r.CustomerID = c.CustomerID)
                           ORDER BY c.CustomerID DESC);


/* ---------- TEST 1 + 2: new sale -> 'Sold'; same vehicle again -> UNIQUE error ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 1: A new sale should mark the vehicle as Sold (trg_Sales_Insert)';
    SELECT 'TEST 1 - BEFORE' AS Step, VehicleID, Model, Status FROM dbo.Vehicles WHERE VehicleID = @VehicleID;

    INSERT INTO dbo.Sales (CustomerID, VehicleID, EmployeeID, SalePrice, PaymentType)
    VALUES (@FreeCustID, @VehicleID, @SalesEmpID, 1000000.00, N'Cash');

    SELECT 'TEST 1 - AFTER'  AS Step, VehicleID, Model, Status FROM dbo.Vehicles WHERE VehicleID = @VehicleID;

    PRINT N'TEST 2: The same vehicle cannot be sold twice (UQ_Sales_VehicleID)';
    BEGIN TRY
        INSERT INTO dbo.Sales (CustomerID, VehicleID, EmployeeID, SalePrice, PaymentType)
        VALUES (@HasSaleID, @VehicleID, @SalesEmpID, 1000000.00, N'Cash');
        PRINT N'   FAILED: the second sale was accepted!';
    END TRY
    BEGIN CATCH
        PRINT N'   PASSED, expected error: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;


/* ---------- TEST 3: customer with a sale cannot be deleted (trg_Customers_Delete) ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 3: A customer with a sale cannot be deleted';
    BEGIN TRY
        DELETE FROM dbo.Customers WHERE CustomerID = @HasSaleID;
        PRINT N'   FAILED: the customer was deleted!';
    END TRY
    BEGIN CATCH
        PRINT N'   PASSED, expected error: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

SELECT 'TEST 3 - customer still exists' AS Step, CustomerID, FirstName, LastName
FROM dbo.Customers WHERE CustomerID = @HasSaleID;


/* ---------- TEST 4: customer without sale/service -> archived, then deleted ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 4: A deleted customer without sales should be archived';
    DELETE FROM dbo.Customers WHERE CustomerID = @FreeCustID;

    SELECT 'TEST 4 - rows left in Customers (expect 0)' AS Step, COUNT(*) AS RowsLeft
    FROM dbo.Customers WHERE CustomerID = @FreeCustID;

    SELECT 'TEST 4 - archive row' AS Step, *
    FROM dbo.DeletedCustomerRecords WHERE CustomerID = @FreeCustID;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;


/* ---------- TEST 5: technician cannot sell -> error + ROLLBACK ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 5: A technician cannot make a sale';
    BEGIN TRY
        INSERT INTO dbo.Sales (CustomerID, VehicleID, EmployeeID, SalePrice, PaymentType)
        VALUES (@FreeCustID, @VehicleID, @TechEmpID, 1000000.00, N'Cash');
        PRINT N'   FAILED: the technician made a sale!';
    END TRY
    BEGIN CATCH
        PRINT N'   PASSED, expected error: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

SELECT 'TEST 5 - vehicle still InStock' AS Step, VehicleID, Model, Status
FROM dbo.Vehicles WHERE VehicleID = @VehicleID;


/* ---------- TEST 6: deleted sale -> archived, vehicle back to InStock ---------- */
DECLARE @FreeSaleID INT = (SELECT TOP 1 s.SaleID FROM dbo.Sales s
                           WHERE NOT EXISTS (SELECT 1 FROM dbo.ServiceRecords r WHERE r.VehicleID = s.VehicleID)
                           ORDER BY s.SaleID DESC);
DECLARE @SoldVehID  INT = (SELECT VehicleID FROM dbo.Sales WHERE SaleID = @FreeSaleID);

BEGIN TRANSACTION;

    PRINT N'TEST 6: A deleted sale should be archived and its vehicle should be InStock again (trg_Sales_Delete)';
    DELETE FROM dbo.Sales WHERE SaleID = @FreeSaleID;

    SELECT 'TEST 6 - vehicle (expect InStock)' AS Step, VehicleID, Model, Status
    FROM dbo.Vehicles WHERE VehicleID = @SoldVehID;

    SELECT 'TEST 6 - archive row' AS Step, *
    FROM dbo.DeletedSalesRecords WHERE SaleID = @FreeSaleID;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;


/* ---------- TEST 7: sale of a serviced vehicle cannot be deleted ---------- */
DECLARE @ServicedSaleID INT = (SELECT TOP 1 s.SaleID FROM dbo.Sales s
                               JOIN dbo.ServiceRecords r ON r.VehicleID = s.VehicleID
                                                        AND r.CustomerID = s.CustomerID
                               ORDER BY s.SaleID);

BEGIN TRANSACTION;

    PRINT N'TEST 7: The sale of a serviced vehicle cannot be deleted';
    IF @ServicedSaleID IS NULL
        PRINT N'   SKIPPED: no serviced vehicle (run data/service_records.sql first)';
    ELSE
    BEGIN TRY
        DELETE FROM dbo.Sales WHERE SaleID = @ServicedSaleID;
        PRINT N'   FAILED: the sale was deleted!';
    END TRY
    BEGIN CATCH
        PRINT N'   PASSED, expected error: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;


/* ---------- REPORTS (read only, no transaction needed) ---------- */
PRINT N'REPORT 2: sp_SearchCustomer (last name contains "Öz")';
EXEC dbo.sp_SearchCustomer @LastName = N'Öz';

PRINT N'REPORT 3: sp_MonthlySales 2026';
EXEC dbo.sp_MonthlySales @Year = 2026;

PRINT N'Done. All test changes were rolled back (ROLLBACK).';
GO
