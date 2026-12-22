USE VehicleSalesAndServices;
GO

/* trg_Vehicles_PriceUpdate
   When ListPrice changes, write the old and new price to PriceChangeLog. */
CREATE OR ALTER TRIGGER dbo.trg_Vehicles_PriceUpdate
ON dbo.Vehicles
FOR UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Exit if the UPDATE did not touch the ListPrice column
    IF NOT UPDATE(ListPrice) RETURN;

    -- Log only the rows where the price really changed
    INSERT INTO dbo.PriceChangeLog (VehicleID, OldPrice, NewPrice)
    SELECT i.VehicleID, d.ListPrice, i.ListPrice
    FROM inserted i
    JOIN deleted d ON d.VehicleID = i.VehicleID
    WHERE i.ListPrice <> d.ListPrice;
END;
GO

/* trg_Vehicles_Delete
   A sold vehicle cannot be deleted.
   An unsold vehicle is first copied to DeletedVehicleRecords, then deleted. */
CREATE OR ALTER TRIGGER dbo.trg_Vehicles_Delete
ON dbo.Vehicles
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;   -- on error, roll back everything (including the archive copy)

    -- Block the delete if any of the vehicles has a sale record
    IF EXISTS (SELECT 1 FROM dbo.Sales s JOIN deleted d ON d.VehicleID = s.VehicleID)
    BEGIN
        RAISERROR(N'A sold vehicle cannot be deleted.', 16, 1);
        RETURN;
    END;
        -- Block the delete if any of the vehicles has service records
    IF EXISTS (SELECT 1 FROM dbo.ServiceRecords r JOIN deleted d ON d.VehicleID = r.VehicleID)
    BEGIN
        RAISERROR(N'A vehicle with service records cannot be deleted.', 16, 1);
        RETURN;
    END;

    -- 1) Copy to the archive first
    INSERT INTO dbo.DeletedVehicleRecords (VehicleID, VIN, Model, ListPrice, DeletedBy)
        SELECT VehicleID, VIN, Model, ListPrice,
           COALESCE(CONVERT(NVARCHAR(128), SESSION_CONTEXT(N'AppUser')), SUSER_SNAME())
    FROM deleted;

    -- 2) Then really delete (INSTEAD OF: we must do the delete ourselves)
    DELETE v
    FROM dbo.Vehicles v
    JOIN deleted d ON d.VehicleID = v.VehicleID;
END;
GO
