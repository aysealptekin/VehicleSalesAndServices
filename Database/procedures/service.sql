/* =====================================================================
   MODULE    : Service (Person 3)
   FILE      : Database/procedures/service.sql
   PROCEDURES: sp_VehicleServiceHistory -> Report 4 (service history of a vehicle)
               sp_MonthlyServiceRevenue -> Report 5 (service revenue per month)
   DEPENDS   : ServiceRecords, ServiceParts, Vehicles, Brands,
               Customers, Employees
   ===================================================================== */

USE VehicleSalesAndServices;
GO


/* ---------------------------------------------------------------------
   REPORT 4: sp_VehicleServiceHistory
   Lists every service of the vehicles that match the search, with the
   labor cost, the parts cost and the total.
   - Empty parameter (NULL or '') = no filter on that column.
   - Parts cost is summed per service FIRST (derived table "pc"), then
     joined. Joining ServiceParts directly and summing later would
     repeat LaborCost once for every part row (wrong total).
   - LEFT JOIN on pc: a service without parts (labor only) is still
     listed, its PartsCost becomes 0 with ISNULL.

   Examples:
     EXEC dbo.sp_VehicleServiceHistory @VIN   = N'JTD01';
     EXEC dbo.sp_VehicleServiceHistory @Model = N'Corolla';
     EXEC dbo.sp_VehicleServiceHistory;                -- all services
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_VehicleServiceHistory
    @VIN   NVARCHAR(17) = NULL,
    @Model NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- An empty text box from the C# form arrives as '' -> treat as NULL
    SET @VIN   = NULLIF(LTRIM(RTRIM(@VIN)),   N'');
    SET @Model = NULLIF(LTRIM(RTRIM(@Model)), N'');

    SELECT
        r.ServiceID,
        r.ServiceDate,
        b.BrandName,
        v.Model,
        v.VIN,
        c.FirstName + N' ' + c.LastName AS Customer,
        e.FirstName + N' ' + e.LastName AS Technician,
        r.ServiceType,
        r.Description,
        r.Status,
        r.LaborCost,
        ISNULL(pc.PartsCost, 0)               AS PartsCost,
        r.LaborCost + ISNULL(pc.PartsCost, 0) AS TotalCost
    FROM dbo.ServiceRecords AS r
    JOIN dbo.Vehicles       AS v ON v.VehicleID  = r.VehicleID
    JOIN dbo.Brands         AS b ON b.BrandID    = v.BrandID
    JOIN dbo.Customers      AS c ON c.CustomerID = r.CustomerID
    JOIN dbo.Employees      AS e ON e.EmployeeID = r.EmployeeID
    LEFT JOIN
    (
        SELECT ServiceID, SUM(Quantity * UnitPrice) AS PartsCost
        FROM dbo.ServiceParts
        GROUP BY ServiceID
    ) AS pc ON pc.ServiceID = r.ServiceID
    WHERE (@VIN   IS NULL OR v.VIN   LIKE N'%' + @VIN   + N'%')
      AND (@Model IS NULL OR v.Model LIKE N'%' + @Model + N'%')
    ORDER BY v.VIN, r.ServiceDate;
END;
GO


/* ---------------------------------------------------------------------
   REPORT 5: sp_MonthlyServiceRevenue
   For the given year: number of services, labor revenue, parts revenue
   and total revenue in each month.
   - Same idea as Report 4: parts cost is summed per service first, so
     LaborCost is counted only once per service.
   - Open services are included too (work already done in that month).
   - The date filter is a range, so an index on ServiceDate could be used.

   Example:
     EXEC dbo.sp_MonthlyServiceRevenue @Year = 2026;
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_MonthlyServiceRevenue
    @Year INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MONTH(r.ServiceDate)                          AS ServiceMonth,
        COUNT(*)                                      AS ServiceCount,
        SUM(r.LaborCost)                              AS LaborRevenue,
        SUM(ISNULL(pc.PartsCost, 0))                  AS PartsRevenue,
        SUM(r.LaborCost + ISNULL(pc.PartsCost, 0))    AS TotalRevenue
    FROM dbo.ServiceRecords AS r
    LEFT JOIN
    (
        SELECT ServiceID, SUM(Quantity * UnitPrice) AS PartsCost
        FROM dbo.ServiceParts
        GROUP BY ServiceID
    ) AS pc ON pc.ServiceID = r.ServiceID
    WHERE r.ServiceDate >= DATEFROMPARTS(@Year, 1, 1)
      AND r.ServiceDate <  DATEFROMPARTS(@Year + 1, 1, 1)
    GROUP BY MONTH(r.ServiceDate)
    ORDER BY ServiceMonth;
END;
GO
