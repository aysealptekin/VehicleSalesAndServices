/* =====================================================================
   MODULE    : Sales (Customers + Sales)
   FILE      : Database/procedures/sales.sql
   PROCEDURES: sp_SearchCustomer  -> Report 2 (search by first/last name)
               sp_MonthlySales    -> Report 3 (sales per employee per month)
   DEPENDS   : Customers, Sales, Vehicles, Brands, Employees
   ===================================================================== */

USE VehicleSalesAndServices;
GO


/* ---------------------------------------------------------------------
   REPORT 2: sp_SearchCustomer
   Search customers by first name, last name, or both, and list the
   vehicles they bought.
   - Empty parameter (NULL or '') = no filter on that column.
     So one procedure covers: first name / last name / first + last.
   - LIKE '%text%' = "contains" search.
   - LEFT JOIN: customers WITHOUT a sale are also listed
     (their vehicle columns are NULL). INNER JOIN would hide them.

   Examples:
     EXEC dbo.sp_SearchCustomer @LastName  = N'Öz';
     EXEC dbo.sp_SearchCustomer @FirstName = N'Ali';
     EXEC dbo.sp_SearchCustomer @FirstName = N'Mustafa', @LastName = N'Öztürk';
     EXEC dbo.sp_SearchCustomer;                       -- all customers
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_SearchCustomer
    @FirstName NVARCHAR(50) = NULL,
    @LastName  NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- An empty text box from the C# form arrives as '' -> treat as NULL
    SET @FirstName = NULLIF(LTRIM(RTRIM(@FirstName)), N'');
    SET @LastName  = NULLIF(LTRIM(RTRIM(@LastName)),  N'');

    SELECT
        c.CustomerID,
        c.FirstName,
        c.LastName,
        c.Phone,
        c.City,
        s.SaleID,
        s.SaleDate,
        b.BrandName,
        v.Model,
        v.ModelYear,
        s.SalePrice,
        s.PaymentType
    FROM      dbo.Customers AS c
    LEFT JOIN dbo.Sales     AS s ON s.CustomerID = c.CustomerID
    LEFT JOIN dbo.Vehicles  AS v ON v.VehicleID  = s.VehicleID
    LEFT JOIN dbo.Brands    AS b ON b.BrandID    = v.BrandID
    WHERE (@FirstName IS NULL OR c.FirstName LIKE N'%' + @FirstName + N'%')
      AND (@LastName  IS NULL OR c.LastName  LIKE N'%' + @LastName  + N'%')
    ORDER BY c.LastName, c.FirstName, s.SaleDate;
END;
GO


/* ---------------------------------------------------------------------
   REPORT 3: sp_MonthlySales
   For the given year: how many cars each salesperson sold in each
   month, and the total amount.
   - GROUP BY puts rows into groups (employee + month).
   - COUNT(*) counts the sales in each group, SUM adds the prices.
   - The date filter is written as a range (>= Jan 1 AND < next Jan 1)
     instead of YEAR(SaleDate) = @Year, so SQL Server can use an index
     on SaleDate if one is added later.

   Example:
     EXEC dbo.sp_MonthlySales @Year = 2026;
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_MonthlySales
    @Year INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.EmployeeID,
        e.FirstName + N' ' + e.LastName AS Employee,
        MONTH(s.SaleDate)               AS SaleMonth,
        COUNT(*)                        AS SaleCount,
        SUM(s.SalePrice)                AS TotalAmount
    FROM dbo.Sales     AS s
    JOIN dbo.Employees AS e ON e.EmployeeID = s.EmployeeID
    WHERE s.SaleDate >= DATEFROMPARTS(@Year, 1, 1)
      AND s.SaleDate <  DATEFROMPARTS(@Year + 1, 1, 1)
    GROUP BY e.EmployeeID, e.FirstName, e.LastName, MONTH(s.SaleDate)
    ORDER BY SaleMonth, Employee;
END;
GO
