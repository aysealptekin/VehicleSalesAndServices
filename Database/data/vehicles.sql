USE VehicleSalesAndServices;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Brands)
INSERT INTO dbo.Brands (BrandName, Country) VALUES
    (N'Toyota',     N'Japan'),
    (N'Volkswagen', N'Germany'),
    (N'Renault',    N'France'),
    (N'Ford',       N'USA'),
    (N'Hyundai',    N'South Korea'),
    (N'Fiat',       N'Italy');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Vehicles)
INSERT INTO dbo.Vehicles (BrandID, Model, ModelYear, VIN, Color, ListPrice, Status) VALUES
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Toyota'),     N'Corolla',       2023, N'JTD01K4M7P2R5T8V1', N'White',  1150000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Toyota'),     N'Yaris',         2022, N'JTD02K4M7P2R5T8V1', N'Gray',    870000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Toyota'),     N'C-HR',          2024, N'JTD03K4M7P2R5T8V1', N'Black',  1480000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Toyota'),     N'RAV4',          2023, N'JTD04K4M7P2R5T8V1', N'Red',    2050000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Toyota'),     N'Corolla Cross', 2024, N'JTD05K4M7P2R5T8V1', N'Blue',   1390000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Volkswagen'), N'Golf',          2023, N'WVW06K4M7P2R5T8V1', N'Gray',   1320000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Volkswagen'), N'Passat',        2022, N'WVW07K4M7P2R5T8V1', N'Black',  1750000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Volkswagen'), N'Tiguan',        2024, N'WVW08K4M7P2R5T8V1', N'White',  2200000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Renault'),    N'Clio',          2024, N'VF109K4M7P2R5T8V1', N'Orange',  920000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Renault'),    N'Megane',        2023, N'VF110K4M7P2R5T8V1', N'Blue',   1180000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Renault'),    N'Austral',       2024, N'VF111K4M7P2R5T8V1', N'Gray',   1690000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Ford'),       N'Focus',         2022, N'WF012K4M7P2R5T8V1', N'White',   990000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Ford'),       N'Puma',          2023, N'WF013K4M7P2R5T8V1', N'Red',    1260000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Ford'),       N'Kuga',          2024, N'WF014K4M7P2R5T8V1', N'Black',  1840000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Hyundai'),    N'i20',           2023, N'KMH15K4M7P2R5T8V1', N'White',   840000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Hyundai'),    N'Tucson',        2024, N'KMH16K4M7P2R5T8V1', N'Gray',   1930000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Hyundai'),    N'Bayon',         2023, N'KMH17K4M7P2R5T8V1', N'Yellow',  960000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Fiat'),       N'Tipo',          2023, N'ZFA18K4M7P2R5T8V1', N'White',   780000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Fiat'),       N'Tipo Cross',    2024, N'ZFA19K4M7P2R5T8V1', N'Gray',    890000.00, 'InStock'),
    ((SELECT BrandID FROM dbo.Brands WHERE BrandName = N'Fiat'),       N'500X',          2022, N'ZFA20K4M7P2R5T8V1', N'Red',    1010000.00, 'InStock');
GO