/* =====================================================================
   MODULE  : Sales (Customers + Sales)
   FILE    : Database/triggers/sales.sql
   TRIGGERS: trg_Sales_Insert      (FOR INSERT)
             trg_Sales_Delete      (INSTEAD OF DELETE)
             trg_Customers_Delete  (INSTEAD OF DELETE)
   DEPENDS : Vehicles, Employees, ServiceRecords, DeletedSalesRecords tables
   ===================================================================== */

USE VehicleSalesAndServices;
GO


/* ---------------------------------------------------------------------
   trg_Sales_Delete  (INSTEAD OF DELETE)
   Without this trigger a deleted sale left its vehicle as 'Sold', and
   frmSales lists only 'InStock' vehicles: the car was lost for good.
   'deleted' = the sale rows someone wants to delete.
   1) The vehicle was serviced after the sale -> error, nothing deleted.
      (The service record belongs to this customer; selling the car
      again would leave someone else's history on it.)
   2) Otherwise: copy to DeletedSalesRecords, delete the sale, and put
      the vehicle back to 'InStock' so it can be sold again.
   DeletedBy: same rule as trg_Customers_Delete.
   --------------------------------------------------------------------- */
CREATE OR ALTER TRIGGER dbo.trg_Sales_Delete
ON dbo.Sales
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1) A serviced vehicle's sale cannot be deleted
    IF EXISTS (
        SELECT 1
        FROM deleted AS d
        JOIN dbo.ServiceRecords AS sr ON sr.VehicleID  = d.VehicleID
                                     AND sr.CustomerID = d.CustomerID
    )
    BEGIN
        RAISERROR(N'A sale cannot be deleted after the vehicle was serviced.', 16, 1);
        RETURN;
    END;

    -- 2a) Archive
    INSERT INTO dbo.DeletedSalesRecords
        (SaleID, CustomerID, VehicleID, EmployeeID, SaleDate, SalePrice, PaymentType, DeletedBy)
    SELECT
        d.SaleID, d.CustomerID, d.VehicleID, d.EmployeeID, d.SaleDate, d.SalePrice, d.PaymentType,
        ISNULL(CAST(SESSION_CONTEXT(N'AppUser') AS NVARCHAR(128)), SUSER_SNAME())
    FROM deleted AS d;

    -- 2b) Real delete
    DELETE s
    FROM dbo.Sales AS s
    JOIN deleted   AS d ON d.SaleID = s.SaleID;

    -- 2c) The vehicle can be sold again
    UPDATE v
    SET    v.Status = 'InStock'
    FROM   dbo.Vehicles AS v
    JOIN   deleted      AS d ON d.VehicleID = v.VehicleID;
END;
GO


/* ---------------------------------------------------------------------
   trg_Sales_Insert  (FOR INSERT = AFTER INSERT)
   Runs AFTER new rows are added to Sales.
   'inserted' = the new sale rows (can be more than one row).
   1) Only staff with Position = 'Sales' can make a sale.
      If not: error + ROLLBACK (the new sale rows are removed).
   2) The sold vehicles get Status = 'Sold'.
   --------------------------------------------------------------------- */
CREATE OR ALTER TRIGGER dbo.trg_Sales_Insert
ON dbo.Sales
FOR INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1) Seller must be Sales staff
    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        JOIN dbo.Employees AS e ON e.EmployeeID = i.EmployeeID
        WHERE e.Position <> 'Sales'
    )
    BEGIN
        RAISERROR(N'Only Sales staff can make a sale.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    -- 2) Mark sold vehicles
    UPDATE v
    SET    v.Status = 'Sold'
    FROM   dbo.Vehicles AS v
    JOIN   inserted AS i ON i.VehicleID = v.VehicleID;
END;
GO


/* ---------------------------------------------------------------------
   trg_Customers_Delete  (INSTEAD OF DELETE)
   Runs INSTEAD OF the delete: the DELETE does not happen by itself,
   this trigger decides.
   'deleted' = the customer rows someone wants to delete.
   1) Customer has a sale           -> error, nothing is deleted.
   2) Customer has a service record -> error, nothing is deleted.
   3) Otherwise: copy to DeletedCustomerRecords, then really delete.
   DeletedBy: the application user if the C# app set it with
   sp_set_session_context 'AppUser', otherwise the SQL login name.
   --------------------------------------------------------------------- */
CREATE OR ALTER TRIGGER dbo.trg_Customers_Delete
ON dbo.Customers
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1) Customers with a sale cannot be deleted
    IF EXISTS (
        SELECT 1
        FROM deleted AS d
        JOIN dbo.Sales AS s ON s.CustomerID = d.CustomerID
    )
    BEGIN
        RAISERROR(N'A customer with a sale cannot be deleted.', 16, 1);
        RETURN;
    END;

    -- 2) Customers with a service record cannot be deleted
    IF EXISTS (
        SELECT 1
        FROM deleted AS d
        JOIN dbo.ServiceRecords AS sr ON sr.CustomerID = d.CustomerID
    )
    BEGIN
        RAISERROR(N'A customer with a service record cannot be deleted.', 16, 1);
        RETURN;
    END;

    -- 3a) Archive
    INSERT INTO dbo.DeletedCustomerRecords
        (CustomerID, FirstName, LastName, Phone, Email, City, DeletedBy)
    SELECT
        d.CustomerID, d.FirstName, d.LastName, d.Phone, d.Email, d.City,
        ISNULL(CAST(SESSION_CONTEXT(N'AppUser') AS NVARCHAR(128)), SUSER_SNAME())
    FROM deleted AS d;

    -- 3b) Real delete
    DELETE c
    FROM dbo.Customers AS c
    JOIN deleted   AS d ON d.CustomerID = c.CustomerID;
END;
GO
