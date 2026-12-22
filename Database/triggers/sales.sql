/* =====================================================================
   MODULE  : Sales (Customers + Sales)
   FILE    : Database/triggers/sales.sql
   TRIGGERS: trg_Sales_Insert      (FOR INSERT)
             trg_Customers_Delete  (INSTEAD OF DELETE)
   DEPENDS : Vehicles, Employees, ServiceRecords tables
   ===================================================================== */

USE VehicleSalesAndServices;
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
