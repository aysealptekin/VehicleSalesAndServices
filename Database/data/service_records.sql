/* =====================================================================
   MODULE : Service (Person 3)
   FILE   : Database/data/service_records.sql
   CONTENT: 8 service records + the parts used in them (sample data)
   DEPENDS: Vehicles + Sales  (data/vehicles.sql, data/sales.sql)
            Employees + Parts (data/service.sql)
            trg_ServiceParts_Insert (triggers/service.sql) must exist,
            otherwise the part stock is not decreased.
   WHY A SEPARATE FILE?
            A service record belongs to the customer who OWNS the car,
            and the owner comes from the Sales table. So this file must
            run AFTER data/sales.sql, while data/sales.sql needs the
            employees in data/service.sql. Putting it in data/service.sql
            would make the two files wait for each other.
   ===================================================================== */

USE VehicleSalesAndServices;
GO


/* ---------------------------------------------------------------------
   SERVICE RECORDS (8 rows)
   No IDs are written. Each row uses values that never change:
   vehicle VIN and technician Phone. The customer is the vehicle's
   owner, found with JOIN dbo.Sales.
   The Corolla has two services (vehicle history example).
   The Golf inspection uses no parts (labor only).
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.ServiceRecords)
BEGIN
    DECLARE @ServiceData TABLE
    (
        VIN             NVARCHAR(17),
        TechnicianPhone NVARCHAR(20),
        ServiceDate     DATETIME,
        ServiceType     NVARCHAR(30),
        Description     NVARCHAR(500),
        LaborCost       DECIMAL(10,2),
        Status          NVARCHAR(20)
    );

    INSERT INTO @ServiceData (VIN, TechnicianPhone, ServiceDate, ServiceType, Description, LaborCost, Status)
    VALUES
        (N'JTD01K4M7P2R5T8V1', N'05551110004', '20260415', N'Maintenance', N'15,000 km periodic maintenance',   1500.00, N'Closed'),  -- Corolla
        (N'JTD01K4M7P2R5T8V1', N'05551110005', '20261010', N'Maintenance', N'30,000 km periodic maintenance',   1500.00, N'Closed'),  -- Corolla
        (N'JTD02K4M7P2R5T8V1', N'05551110006', '20260520', N'Repair',      N'Brake pads and discs replaced',    2000.00, N'Closed'),  -- Yaris
        (N'JTD03K4M7P2R5T8V1', N'05551110004', '20260610', N'Maintenance', N'Oil change and spark plugs',       1500.00, N'Closed'),  -- C-HR
        (N'JTD04K4M7P2R5T8V1', N'05551110005', '20260805', N'Repair',      N'Battery replaced',                  800.00, N'Closed'),  -- RAV4
        (N'WVW06K4M7P2R5T8V1', N'05551110006', '20260915', N'Inspection',  N'General check before a long trip',  600.00, N'Closed'),  -- Golf
        (N'WVW07K4M7P2R5T8V1', N'05551110004', '20261120', N'Repair',      N'Water pump and thermostat replaced', 2500.00, N'Closed'), -- Passat
        (N'WVW08K4M7P2R5T8V1', N'05551110005', '20261205', N'Maintenance', N'15,000 km periodic maintenance',   1800.00, N'Open');    -- Tiguan

    -- INNER JOIN drops a row when its vehicle, sale or technician is
    -- missing. If fewer rows match than we have, insert nothing.
    IF (SELECT COUNT(*)
        FROM @ServiceData  AS x
        JOIN dbo.Vehicles  AS v ON v.VIN       = x.VIN
        JOIN dbo.Sales     AS s ON s.VehicleID = v.VehicleID
        JOIN dbo.Employees AS e ON e.Phone     = x.TechnicianPhone)
       < (SELECT COUNT(*) FROM @ServiceData)
    BEGIN
        PRINT N'Service data skipped: vehicle, sales or employee data is missing. Run their data files first.';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.ServiceRecords
            (VehicleID, CustomerID, EmployeeID, ServiceDate, ServiceType, Description, LaborCost, Status)
        SELECT v.VehicleID, s.CustomerID, e.EmployeeID,
               x.ServiceDate, x.ServiceType, x.Description, x.LaborCost, x.Status
        FROM @ServiceData  AS x
        JOIN dbo.Vehicles  AS v ON v.VIN       = x.VIN
        JOIN dbo.Sales     AS s ON s.VehicleID = v.VehicleID
        JOIN dbo.Employees AS e ON e.Phone     = x.TechnicianPhone;
    END
END;
GO


/* ---------------------------------------------------------------------
   SERVICE PARTS
   A service is found by its vehicle VIN + service date (unique in this
   sample data). UnitPrice is copied from Parts at the moment of the
   service, so a later price change in Parts does not change old bills.
   trg_ServiceParts_Insert decreases Parts.StockQty for these rows.
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.ServiceParts)
   AND EXISTS (SELECT 1 FROM dbo.ServiceRecords)
BEGIN
    DECLARE @PartData TABLE
    (
        VIN         NVARCHAR(17),
        ServiceDate DATETIME,
        PartName    NVARCHAR(100),
        Quantity    INT
    );

    INSERT INTO @PartData (VIN, ServiceDate, PartName, Quantity)
    VALUES
        (N'JTD01K4M7P2R5T8V1', '20260415', N'Engine Oil',   1),
        (N'JTD01K4M7P2R5T8V1', '20260415', N'Oil Filter',   1),
        (N'JTD01K4M7P2R5T8V1', '20260415', N'Air Filter',   1),
        (N'JTD01K4M7P2R5T8V1', '20261010', N'Engine Oil',   1),
        (N'JTD01K4M7P2R5T8V1', '20261010', N'Oil Filter',   1),
        (N'JTD01K4M7P2R5T8V1', '20261010', N'Cabin Filter', 1),
        (N'JTD02K4M7P2R5T8V1', '20260520', N'Brake Pads',   1),
        (N'JTD02K4M7P2R5T8V1', '20260520', N'Brake Disc',   2),
        (N'JTD03K4M7P2R5T8V1', '20260610', N'Engine Oil',   1),
        (N'JTD03K4M7P2R5T8V1', '20260610', N'Oil Filter',   1),
        (N'JTD03K4M7P2R5T8V1', '20260610', N'Spark Plug',   4),
        (N'JTD04K4M7P2R5T8V1', '20260805', N'Battery',      1),
        (N'WVW07K4M7P2R5T8V1', '20261120', N'Water Pump',   1),
        (N'WVW07K4M7P2R5T8V1', '20261120', N'Thermostat',   1),
        (N'WVW08K4M7P2R5T8V1', '20261205', N'Engine Oil',   1),
        (N'WVW08K4M7P2R5T8V1', '20261205', N'Oil Filter',   1),
        (N'WVW08K4M7P2R5T8V1', '20261205', N'Fuel Filter',  1);

    INSERT INTO dbo.ServiceParts (ServiceID, PartID, Quantity, UnitPrice)
    SELECT r.ServiceID, p.PartID, x.Quantity, p.UnitPrice
    FROM @PartData          AS x
    JOIN dbo.Vehicles       AS v ON v.VIN         = x.VIN
    JOIN dbo.ServiceRecords AS r ON r.VehicleID   = v.VehicleID
                                AND r.ServiceDate = x.ServiceDate
    JOIN dbo.Parts          AS p ON p.PartName    = x.PartName;
END;
GO
