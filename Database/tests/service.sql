/* =====================================================================
   MODULE : Service (Person 3)
   FILE   : Database/tests/service.sql
   PURPOSE: Shows that the ServiceParts triggers and the reports work.
   SAFE   : Every test runs in its OWN transaction and is ROLLED BACK,
            so the database is not changed.
   Run AFTER the tables, triggers, procedures and data files.
   ===================================================================== */

USE VehicleSalesAndServices;
GO

SET NOCOUNT ON;

-- Test inputs
DECLARE @VehicleID  INT = (SELECT TOP 1 VehicleID  FROM dbo.Sales ORDER BY VehicleID);
DECLARE @CustomerID INT = (SELECT CustomerID FROM dbo.Sales WHERE VehicleID = @VehicleID);
DECLARE @TechEmpID  INT = (SELECT TOP 1 EmployeeID FROM dbo.Employees WHERE Position = N'Technician' ORDER BY EmployeeID);
DECLARE @PartID     INT = (SELECT TOP 1 PartID FROM dbo.Parts WHERE StockQty >= 2 ORDER BY PartID);
DECLARE @ServiceID  INT;


/* ---------- TEST 1: using a part decreases its stock ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 1: Adding a part to a service should decrease the stock (trg_ServiceParts_Insert)';
    SELECT 'TEST 1 - BEFORE' AS Step, PartID, PartName, StockQty FROM dbo.Parts WHERE PartID = @PartID;

    INSERT INTO dbo.ServiceRecords (VehicleID, CustomerID, EmployeeID, ServiceType, LaborCost)
    VALUES (@VehicleID, @CustomerID, @TechEmpID, N'Repair', 500.00);
    SET @ServiceID = SCOPE_IDENTITY();

    INSERT INTO dbo.ServiceParts (ServiceID, PartID, Quantity, UnitPrice)
    SELECT @ServiceID, PartID, 2, UnitPrice FROM dbo.Parts WHERE PartID = @PartID;

    SELECT 'TEST 1 - AFTER (expect 2 less)' AS Step, PartID, PartName, StockQty FROM dbo.Parts WHERE PartID = @PartID;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;


/* ---------- TEST 2: more than the stock -> error + ROLLBACK ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 2: Using more parts than the stock should fail';
    INSERT INTO dbo.ServiceRecords (VehicleID, CustomerID, EmployeeID, ServiceType, LaborCost)
    VALUES (@VehicleID, @CustomerID, @TechEmpID, N'Repair', 500.00);
    SET @ServiceID = SCOPE_IDENTITY();

    BEGIN TRY
        INSERT INTO dbo.ServiceParts (ServiceID, PartID, Quantity, UnitPrice)
        SELECT @ServiceID, PartID, StockQty + 1, UnitPrice FROM dbo.Parts WHERE PartID = @PartID;
        PRINT N'   FAILED: the part was used without enough stock!';
    END TRY
    BEGIN CATCH
        PRINT N'   PASSED, expected error: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

SELECT 'TEST 2 - stock not changed' AS Step, PartID, PartName, StockQty FROM dbo.Parts WHERE PartID = @PartID;


/* ---------- TEST 3: removing a part gives its stock back ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 3: Removing a part from a service should give the stock back (trg_ServiceParts_Delete)';
    INSERT INTO dbo.ServiceRecords (VehicleID, CustomerID, EmployeeID, ServiceType, LaborCost)
    VALUES (@VehicleID, @CustomerID, @TechEmpID, N'Repair', 500.00);
    SET @ServiceID = SCOPE_IDENTITY();

    INSERT INTO dbo.ServiceParts (ServiceID, PartID, Quantity, UnitPrice)
    SELECT @ServiceID, PartID, 2, UnitPrice FROM dbo.Parts WHERE PartID = @PartID;
    SELECT 'TEST 3 - PART USED' AS Step, PartID, PartName, StockQty FROM dbo.Parts WHERE PartID = @PartID;

    DELETE FROM dbo.ServiceParts WHERE ServiceID = @ServiceID;
    SELECT 'TEST 3 - PART REMOVED (expect 2 more)' AS Step, PartID, PartName, StockQty FROM dbo.Parts WHERE PartID = @PartID;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;


/* ---------- REPORTS (read only) ---------- */
PRINT N'REPORT 4: sp_VehicleServiceHistory (model contains "Corolla")';
EXEC dbo.sp_VehicleServiceHistory @Model = N'Corolla';

PRINT N'REPORT 5: sp_MonthlyServiceRevenue 2026';
EXEC dbo.sp_MonthlyServiceRevenue @Year = 2026;

PRINT N'Done. All test changes were rolled back (ROLLBACK).';
GO
