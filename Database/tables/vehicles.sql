USE VehicleSalesAndServices;   
GO

-- 1) Brands
IF OBJECT_ID(N'dbo.Brands', N'U') IS NULL
CREATE TABLE dbo.Brands (
    BrandID    INT IDENTITY(1,1) CONSTRAINT PK_Brands PRIMARY KEY,
    BrandName  NVARCHAR(50) NOT NULL CONSTRAINT UQ_Brands_BrandName UNIQUE,
    Country    NVARCHAR(50) NULL
);
GO

-- 2) Vehicles
IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
CREATE TABLE dbo.Vehicles (
    VehicleID  INT IDENTITY(1,1) CONSTRAINT PK_Vehicles PRIMARY KEY,
    BrandID    INT NOT NULL
               CONSTRAINT FK_Vehicles_Brands REFERENCES dbo.Brands(BrandID),
    Model      NVARCHAR(50)  NOT NULL,
    ModelYear  INT           NULL,
    VIN        NVARCHAR(17)  NOT NULL CONSTRAINT UQ_Vehicles_VIN UNIQUE,
    Color      NVARCHAR(30)  NULL,
    ListPrice  DECIMAL(12,2) NOT NULL
               CONSTRAINT CK_Vehicles_ListPrice CHECK (ListPrice > 0),
    Status     NVARCHAR(20)  NOT NULL
               CONSTRAINT DF_Vehicles_Status DEFAULT 'InStock'
               CONSTRAINT CK_Vehicles_Status CHECK (Status IN ('InStock','Sold'))
);
GO

-- 3) PriceChangeLog
IF OBJECT_ID(N'dbo.PriceChangeLog', N'U') IS NULL
CREATE TABLE dbo.PriceChangeLog (
    LogID      INT IDENTITY(1,1) CONSTRAINT PK_PriceChangeLog PRIMARY KEY,
    VehicleID  INT           NOT NULL,
    OldPrice   DECIMAL(12,2) NOT NULL,
    NewPrice   DECIMAL(12,2) NOT NULL,
    ChangedAt  DATETIME      NOT NULL CONSTRAINT DF_PriceChangeLog_ChangedAt DEFAULT GETDATE()
);
GO

-- 4) DeletedVehicleRecords
IF OBJECT_ID(N'dbo.DeletedVehicleRecords', N'U') IS NULL
CREATE TABLE dbo.DeletedVehicleRecords (
    LogID      INT IDENTITY(1,1) CONSTRAINT PK_DeletedVehicleRecords PRIMARY KEY,
    VehicleID  INT           NOT NULL,
    VIN        NVARCHAR(17)  NULL,
    Model      NVARCHAR(50)  NULL,
    ListPrice  DECIMAL(12,2) NULL,
    DeletedAt  DATETIME      NOT NULL CONSTRAINT DF_DeletedVehicleRecords_DeletedAt DEFAULT GETDATE(),
    DeletedBy  NVARCHAR(128)  NULL    
);
GO

-- 5) Index
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Vehicles_Model' AND object_id = OBJECT_ID(N'dbo.Vehicles'))
CREATE INDEX IX_Vehicles_Model ON dbo.Vehicles(Model);
GO