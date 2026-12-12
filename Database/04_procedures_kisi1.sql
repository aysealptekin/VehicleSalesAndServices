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