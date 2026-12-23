USE VehicleSalesAndServices;
GO

/* sp_SearchVehicle (Report 1)
   Search in-stock vehicles by brand and/or model.
   An empty (NULL) parameter means "do not filter on this". */
CREATE OR ALTER PROCEDURE dbo.sp_SearchVehicle
    @Brand NVARCHAR(50) = NULL,
    @Model NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  v.VehicleID,
            b.BrandName,
            v.Model,
            v.ModelYear,
            v.VIN,
            v.Color,
            v.ListPrice,
            v.Status
    FROM dbo.Vehicles v
    JOIN dbo.Brands   b ON b.BrandID = v.BrandID
    WHERE v.Status = 'InStock'
      AND (@Brand IS NULL OR b.BrandName LIKE '%' + @Brand + '%')
      AND (@Model IS NULL OR v.Model     LIKE '%' + @Model + '%')
    ORDER BY b.BrandName, v.Model;
END;
GO
/* sp_DeleteVehicle
   Deletes one vehicle by ID.
   The INSTEAD OF DELETE trigger (trg_Vehicles_Delete) does the checks and the archiving:
   it blocks sold vehicles and vehicles with service records, and copies the deleted
   row to DeletedVehicleRecords before the row is really removed. */
CREATE OR ALTER PROCEDURE dbo.sp_DeleteVehicle
    @VehicleID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE VehicleID = @VehicleID)
    BEGIN
        RAISERROR(N'Vehicle not found.', 16, 1);
        RETURN;
    END;

    DELETE FROM dbo.Vehicles WHERE VehicleID = @VehicleID;
END;
GO