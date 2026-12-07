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

USE AracSatisServis;
GO

SET NOCOUNT ON;

-- Test inputs (read once, before any test changes data)
DECLARE @VehicleID  INT = (SELECT TOP 1 VehicleID  FROM Vehicles  WHERE Status = 'InStock'    ORDER BY VehicleID);
DECLARE @SalesEmpID INT = (SELECT TOP 1 EmployeeID FROM Employees WHERE Position = 'Sales'      ORDER BY EmployeeID);
DECLARE @TechEmpID  INT = (SELECT TOP 1 EmployeeID FROM Employees WHERE Position = 'Technician' ORDER BY EmployeeID);
DECLARE @HasSaleID  INT = (SELECT TOP 1 CustomerID FROM Sales ORDER BY CustomerID);
DECLARE @FreeCustID INT = (SELECT TOP 1 c.CustomerID FROM Customers c
                           WHERE NOT EXISTS (SELECT 1 FROM Sales s          WHERE s.CustomerID = c.CustomerID)
                             AND NOT EXISTS (SELECT 1 FROM ServiceRecords r WHERE r.CustomerID = c.CustomerID)
                           ORDER BY c.CustomerID DESC);


/* ---------- TEST 1 + 2: new sale -> 'Sold'; same vehicle again -> UNIQUE error ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 1: Satış eklenince araç Sold olmalı (trg_Sales_Insert)';
    SELECT 'TEST 1 - BEFORE' AS Step, VehicleID, Model, Status FROM Vehicles WHERE VehicleID = @VehicleID;

    INSERT INTO Sales (CustomerID, VehicleID, EmployeeID, SalePrice, PaymentType)
    VALUES (@FreeCustID, @VehicleID, @SalesEmpID, 1000000.00, N'Cash');

    SELECT 'TEST 1 - AFTER'  AS Step, VehicleID, Model, Status FROM Vehicles WHERE VehicleID = @VehicleID;

    PRINT N'TEST 2: Aynı araç tekrar satılamamalı (UQ_Sales_VehicleID)';
    BEGIN TRY
        INSERT INTO Sales (CustomerID, VehicleID, EmployeeID, SalePrice, PaymentType)
        VALUES (@HasSaleID, @VehicleID, @SalesEmpID, 1000000.00, N'Cash');
        PRINT N'   BAŞARISIZ: ikinci satış kabul edildi!';
    END TRY
    BEGIN CATCH
        PRINT N'   BAŞARILI, beklenen hata: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;


/* ---------- TEST 3: customer with a sale cannot be deleted (trg_Customers_Delete) ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 3: Satışı olan müşteri silinememeli';
    BEGIN TRY
        DELETE FROM Customers WHERE CustomerID = @HasSaleID;
        PRINT N'   BAŞARISIZ: müşteri silindi!';
    END TRY
    BEGIN CATCH
        PRINT N'   BAŞARILI, beklenen hata: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

SELECT 'TEST 3 - customer still exists' AS Step, CustomerID, FirstName, LastName
FROM Customers WHERE CustomerID = @HasSaleID;


/* ---------- TEST 4: customer without sale/service -> archived, then deleted ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 4: Satışsız müşteri silinince arşive düşmeli';
    DELETE FROM Customers WHERE CustomerID = @FreeCustID;

    SELECT 'TEST 4 - rows left in Customers (expect 0)' AS Step, COUNT(*) AS RowsLeft
    FROM Customers WHERE CustomerID = @FreeCustID;

    SELECT 'TEST 4 - archive row' AS Step, *
    FROM DeletedCustomerRecords WHERE CustomerID = @FreeCustID;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;


/* ---------- TEST 5: technician cannot sell -> error + ROLLBACK ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 5: Teknisyen satış yapamamalı';
    BEGIN TRY
        INSERT INTO Sales (CustomerID, VehicleID, EmployeeID, SalePrice, PaymentType)
        VALUES (@FreeCustID, @VehicleID, @TechEmpID, 1000000.00, N'Cash');
        PRINT N'   BAŞARISIZ: teknisyen satış yaptı!';
    END TRY
    BEGIN CATCH
        PRINT N'   BAŞARILI, beklenen hata: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

SELECT 'TEST 5 - vehicle still InStock' AS Step, VehicleID, Model, Status
FROM Vehicles WHERE VehicleID = @VehicleID;


/* ---------- REPORTS (read only, no transaction needed) ---------- */
PRINT N'RAPOR 2: sp_SearchCustomer (soyadında "Öz" geçenler)';
EXEC sp_SearchCustomer @LastName = N'Öz';

PRINT N'RAPOR 3: sp_MonthlySales 2026';
EXEC sp_MonthlySales @Year = 2026;

PRINT N'Bitti. Tüm test değişiklikleri geri alındı (ROLLBACK).';
GO
