USE VehicleSalesAndServices;
GO

-- ==========================================
-- PERSON 3: EMPLOYEE DATA
-- 3 Sales + 3 Technicians
-- ==========================================

IF NOT EXISTS (SELECT 1 FROM Employees)
BEGIN
    INSERT INTO Employees
        (FirstName, LastName, Position, Phone)
    VALUES
        (N'Ahmet', N'Yilmaz', N'Sales', N'05551110001'),
        (N'Ayse', N'Demir', N'Sales', N'05551110002'),
        (N'Mehmet', N'Kaya', N'Sales', N'05551110003'),
        (N'Can', N'Arslan', N'Technician', N'05551110004'),
        (N'Elif', N'Celik', N'Technician', N'05551110005'),
        (N'Burak', N'Aydin', N'Technician', N'05551110006');
END;
GO


-- ==========================================
-- PERSON 3: PARTS DATA
-- 15 Spare Parts
-- ==========================================

IF NOT EXISTS (SELECT 1 FROM Parts)
BEGIN
    INSERT INTO Parts
        (PartName, UnitPrice, StockQty)
    VALUES
        (N'Engine Oil', 850.00, 30),
        (N'Oil Filter', 250.00, 40),
        (N'Air Filter', 400.00, 25),
        (N'Fuel Filter', 350.00, 20),
        (N'Brake Pads', 1200.00, 15),
        (N'Brake Disc', 1800.00, 12),
        (N'Spark Plug', 180.00, 50),
        (N'Battery', 3500.00, 10),
        (N'Radiator', 4500.00, 5),
        (N'Water Pump', 2200.00, 8),
        (N'Alternator', 5500.00, 6),
        (N'Clutch Kit', 6000.00, 7),
        (N'Timing Belt', 1500.00, 10),
        (N'Cabin Filter', 300.00, 30),
        (N'Thermostat', 950.00, 9);
END;
GO

SELECT
    DB_NAME() AS CurrentDatabase,
    OBJECT_ID('dbo.Employees') AS EmployeesObject,
    OBJECT_ID('dbo.Parts') AS PartsObject;

    SELECT COUNT(*) AS EmployeeCount
FROM Employees;

SELECT COUNT(*) AS PartsCount
FROM Parts;