-- The filtered index UX_Users_EmployeeID needs these settings ON.
-- SSMS turns them on by default, sqlcmd does not.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'VehicleSalesAndServices') IS NULL
BEGIN
    CREATE DATABASE VehicleSalesAndServices;
END;
GO

USE VehicleSalesAndServices;
GO

IF OBJECT_ID(N'dbo.Brands', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Brands
    (
        BrandID   INT          IDENTITY(1,1) NOT NULL,
        BrandName NVARCHAR(50) NOT NULL,
        Country   NVARCHAR(50) NULL,
        CONSTRAINT PK_Brands PRIMARY KEY (BrandID),
        CONSTRAINT UQ_Brands_BrandName UNIQUE (BrandName)
    );
END;
GO

IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehicles
    (
        VehicleID INT           IDENTITY(1,1) NOT NULL,
        BrandID   INT           NOT NULL,
        Model     NVARCHAR(50)  NOT NULL,
        ModelYear INT           NULL,
        VIN       NVARCHAR(17)  NOT NULL,
        Color     NVARCHAR(30)  NULL,
        ListPrice DECIMAL(12,2) NOT NULL,
        Status    NVARCHAR(20)  NOT NULL CONSTRAINT DF_Vehicles_Status DEFAULT (N'InStock'),
        CONSTRAINT PK_Vehicles PRIMARY KEY (VehicleID),
        CONSTRAINT FK_Vehicles_Brands FOREIGN KEY (BrandID)
            REFERENCES dbo.Brands (BrandID),
        CONSTRAINT UQ_Vehicles_VIN UNIQUE (VIN),
        CONSTRAINT CK_Vehicles_ListPrice CHECK (ListPrice > 0),
        CONSTRAINT CK_Vehicles_Status CHECK (Status IN (N'InStock', N'Sold'))
    );
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Vehicles_Model'
      AND object_id = OBJECT_ID(N'dbo.Vehicles')
)
BEGIN
    CREATE INDEX IX_Vehicles_Model ON dbo.Vehicles (Model);
END;
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        CustomerID INT           IDENTITY(1,1) NOT NULL,
        FirstName  NVARCHAR(50)  NOT NULL,
        LastName   NVARCHAR(50)  NOT NULL,
        Phone      NVARCHAR(20)  NULL,
        Email      NVARCHAR(100) NULL,
        City       NVARCHAR(50)  NULL,
        Address    NVARCHAR(200) NULL,
        CreatedAt  DATETIME      NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT (GETDATE()),
        IsActive   BIT           NOT NULL CONSTRAINT DF_Customers_IsActive  DEFAULT (1),
        CONSTRAINT PK_Customers PRIMARY KEY (CustomerID)
    );
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Customers_LastName_FirstName'
      AND object_id = OBJECT_ID(N'dbo.Customers')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Customers_LastName_FirstName
        ON dbo.Customers (LastName, FirstName);
END;
GO

IF OBJECT_ID(N'dbo.Employees', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employees
    (
        EmployeeID INT          IDENTITY(1,1) NOT NULL,
        FirstName  NVARCHAR(50) NOT NULL,
        LastName   NVARCHAR(50) NOT NULL,
        Position   NVARCHAR(30) NOT NULL,
        Phone      NVARCHAR(20) NULL,
        CONSTRAINT PK_Employees PRIMARY KEY (EmployeeID),
        CONSTRAINT CK_Employees_Position CHECK (Position IN (N'Sales', N'Technician', N'Manager'))
    );
END;
GO

IF OBJECT_ID(N'dbo.Parts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Parts
    (
        PartID    INT            IDENTITY(1,1) NOT NULL,
        PartName  NVARCHAR(100)  NOT NULL,
        UnitPrice DECIMAL(10,2)  NOT NULL,
        StockQty  INT            NOT NULL CONSTRAINT DF_Parts_StockQty DEFAULT (0),
        CONSTRAINT PK_Parts PRIMARY KEY (PartID),
        CONSTRAINT CK_Parts_UnitPrice CHECK (UnitPrice >= 0),
        CONSTRAINT CK_Parts_StockQty CHECK (StockQty >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sales
    (
        SaleID      INT           IDENTITY(1,1) NOT NULL,
        CustomerID  INT           NOT NULL,
        VehicleID   INT           NOT NULL,
        EmployeeID  INT           NOT NULL,
        SaleDate    DATETIME      NOT NULL CONSTRAINT DF_Sales_SaleDate DEFAULT (GETDATE()),
        SalePrice   DECIMAL(12,2) NOT NULL,
        PaymentType NVARCHAR(20)  NOT NULL,
        CONSTRAINT PK_Sales PRIMARY KEY (SaleID),
        CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerID)
            REFERENCES dbo.Customers (CustomerID),
        CONSTRAINT FK_Sales_Vehicles FOREIGN KEY (VehicleID)
            REFERENCES dbo.Vehicles (VehicleID),
        CONSTRAINT FK_Sales_Employees FOREIGN KEY (EmployeeID)
            REFERENCES dbo.Employees (EmployeeID),
        CONSTRAINT UQ_Sales_VehicleID UNIQUE (VehicleID),
        CONSTRAINT CK_Sales_SalePrice CHECK (SalePrice > 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.ServiceRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceRecords
    (
        ServiceID   INT            IDENTITY(1,1) NOT NULL,
        VehicleID   INT            NOT NULL,
        CustomerID  INT            NOT NULL,
        EmployeeID  INT            NOT NULL,
        ServiceDate DATETIME       NOT NULL CONSTRAINT DF_ServiceRecords_ServiceDate DEFAULT (GETDATE()),
        ServiceType NVARCHAR(30)   NOT NULL,
        Description NVARCHAR(500)  NULL,
        LaborCost   DECIMAL(10,2)  NOT NULL,
        Status      NVARCHAR(20)   NOT NULL CONSTRAINT DF_ServiceRecords_Status DEFAULT (N'Open'),
        CONSTRAINT PK_ServiceRecords PRIMARY KEY (ServiceID),
        CONSTRAINT FK_ServiceRecords_Vehicles FOREIGN KEY (VehicleID)
            REFERENCES dbo.Vehicles (VehicleID),
        CONSTRAINT FK_ServiceRecords_Customers FOREIGN KEY (CustomerID)
            REFERENCES dbo.Customers (CustomerID),
        CONSTRAINT FK_ServiceRecords_Employees FOREIGN KEY (EmployeeID)
            REFERENCES dbo.Employees (EmployeeID),
        CONSTRAINT CK_ServiceRecords_LaborCost CHECK (LaborCost >= 0)
    );
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_ServiceRecords_VehicleID'
      AND object_id = OBJECT_ID(N'dbo.ServiceRecords')
)
BEGIN
    CREATE INDEX IX_ServiceRecords_VehicleID
        ON dbo.ServiceRecords (VehicleID);
END;
GO

IF OBJECT_ID(N'dbo.ServiceParts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceParts
    (
        ServiceID INT           NOT NULL,
        PartID    INT           NOT NULL,
        Quantity  INT           NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        CONSTRAINT PK_ServiceParts PRIMARY KEY (ServiceID, PartID),
        CONSTRAINT FK_ServiceParts_ServiceRecords FOREIGN KEY (ServiceID)
            REFERENCES dbo.ServiceRecords (ServiceID),
        CONSTRAINT FK_ServiceParts_Parts FOREIGN KEY (PartID)
            REFERENCES dbo.Parts (PartID),
        CONSTRAINT CK_ServiceParts_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_ServiceParts_UnitPrice CHECK (UnitPrice >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserID       INT           IDENTITY(1,1) NOT NULL,
        EmployeeID   INT           NULL,
        Username     NVARCHAR(50)  NOT NULL,
        PasswordHash NVARCHAR(256) NOT NULL,
        Role         NVARCHAR(20)  NOT NULL,
        CanRead      BIT           NOT NULL CONSTRAINT DF_Users_CanRead   DEFAULT (0),
        CanInsert    BIT           NOT NULL CONSTRAINT DF_Users_CanInsert DEFAULT (0),
        CanUpdate    BIT           NOT NULL CONSTRAINT DF_Users_CanUpdate DEFAULT (0),
        CanDelete    BIT           NOT NULL CONSTRAINT DF_Users_CanDelete DEFAULT (0),
        IsActive     BIT           NOT NULL CONSTRAINT DF_Users_IsActive  DEFAULT (1),
        CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserID),
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT FK_Users_Employees FOREIGN KEY (EmployeeID)
            REFERENCES dbo.Employees (EmployeeID),
        CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Sales', N'Tech'))
    );
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_Users_EmployeeID'
      AND object_id = OBJECT_ID(N'dbo.Users')
)
BEGIN
    CREATE UNIQUE INDEX UX_Users_EmployeeID
        ON dbo.Users (EmployeeID)
        WHERE EmployeeID IS NOT NULL;
END;
GO

IF OBJECT_ID(N'dbo.PriceChangeLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PriceChangeLog
    (
        LogID     INT           IDENTITY(1,1) NOT NULL,
        VehicleID INT           NOT NULL,
        OldPrice  DECIMAL(12,2) NOT NULL,
        NewPrice  DECIMAL(12,2) NOT NULL,
        ChangedAt DATETIME      NOT NULL CONSTRAINT DF_PriceChangeLog_ChangedAt DEFAULT (GETDATE()),
        CONSTRAINT PK_PriceChangeLog PRIMARY KEY (LogID)
    );
END;
GO

IF OBJECT_ID(N'dbo.DeletedVehicleRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DeletedVehicleRecords
    (
        LogID     INT            IDENTITY(1,1) NOT NULL,
        VehicleID INT            NOT NULL,
        VIN       NVARCHAR(17)   NULL,
        Model     NVARCHAR(50)   NULL,
        ListPrice DECIMAL(12,2)  NULL,
        DeletedAt DATETIME       NOT NULL CONSTRAINT DF_DeletedVehicleRecords_DeletedAt DEFAULT (GETDATE()),
        DeletedBy NVARCHAR(128)  NULL,
        CONSTRAINT PK_DeletedVehicleRecords PRIMARY KEY (LogID)
    );
END;
GO

IF OBJECT_ID(N'dbo.DeletedCustomerRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DeletedCustomerRecords
    (
        LogID      INT            IDENTITY(1,1) NOT NULL,
        CustomerID INT            NOT NULL,
        FirstName  NVARCHAR(50)   NOT NULL,
        LastName   NVARCHAR(50)   NOT NULL,
        Phone      NVARCHAR(20)   NULL,
        Email      NVARCHAR(100)  NULL,
        City       NVARCHAR(50)   NULL,
        DeletedAt  DATETIME       NOT NULL CONSTRAINT DF_DeletedCustomerRecords_DeletedAt DEFAULT (GETDATE()),
        DeletedBy  NVARCHAR(128)  NULL CONSTRAINT DF_DeletedCustomerRecords_DeletedBy DEFAULT (SUSER_SNAME()),
        CONSTRAINT PK_DeletedCustomerRecords PRIMARY KEY (LogID)
    );
END;
GO

-- Archive of deleted sales (filled by trg_Sales_Delete).
-- No foreign keys on purpose: the original sale row no longer exists.
IF OBJECT_ID(N'dbo.DeletedSalesRecords', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DeletedSalesRecords
    (
        LogID       INT            IDENTITY(1,1) NOT NULL,
        SaleID      INT            NOT NULL,
        CustomerID  INT            NOT NULL,
        VehicleID   INT            NOT NULL,
        EmployeeID  INT            NOT NULL,
        SaleDate    DATETIME       NOT NULL,
        SalePrice   DECIMAL(12,2)  NOT NULL,
        PaymentType NVARCHAR(20)   NOT NULL,
        DeletedAt   DATETIME       NOT NULL CONSTRAINT DF_DeletedSalesRecords_DeletedAt DEFAULT (GETDATE()),
        DeletedBy   NVARCHAR(128)  NULL CONSTRAINT DF_DeletedSalesRecords_DeletedBy DEFAULT (SUSER_SNAME()),
        CONSTRAINT PK_DeletedSalesRecords PRIMARY KEY (LogID)
    );
END;
GO
