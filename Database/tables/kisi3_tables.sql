USE VehicleSalesAndServices;
GO

-- ==========================================
-- PERSON 3: EMPLOYEES TABLE
-- ==========================================

CREATE TABLE Employees
(
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,

    FirstName NVARCHAR(50) NOT NULL,

    LastName NVARCHAR(50) NOT NULL,

    Position NVARCHAR(30) NOT NULL,

    Phone NVARCHAR(20),

    CONSTRAINT CK_Employees_Position
    CHECK (Position IN ('Sales', 'Technician', 'Manager'))
);
GO


-- ==========================================
-- PERSON 3: PARTS TABLE
-- ==========================================

CREATE TABLE Parts
(
    PartID INT IDENTITY(1,1) PRIMARY KEY,

    PartName NVARCHAR(100) NOT NULL,

    UnitPrice DECIMAL(10,2) NOT NULL,

    StockQty INT NOT NULL DEFAULT 0,

    CONSTRAINT CK_Parts_UnitPrice
    CHECK (UnitPrice >= 0),

    CONSTRAINT CK_Parts_StockQty
    CHECK (StockQty >= 0)
);
GO

USE AracSatisServis;
GO

-- ==========================================
-- PERSON 3: SERVICE RECORDS TABLE
-- ==========================================

CREATE TABLE ServiceRecords
(
    ServiceID INT IDENTITY(1,1) PRIMARY KEY,

    VehicleID INT NOT NULL,

    CustomerID INT NOT NULL,

    EmployeeID INT NOT NULL,

    ServiceDate DATETIME NOT NULL DEFAULT GETDATE(),

    ServiceType NVARCHAR(30) NOT NULL,

    Description NVARCHAR(500),

    LaborCost DECIMAL(10,2) NOT NULL,

    Status NVARCHAR(20) NOT NULL DEFAULT 'Open',

    CONSTRAINT FK_ServiceRecords_Employees
    FOREIGN KEY (EmployeeID)
    REFERENCES Employees(EmployeeID),

    CONSTRAINT CK_ServiceRecords_LaborCost
    CHECK (LaborCost >= 0)
);
GO


-- ==========================================
-- PERSON 3: SERVICE PARTS TABLE
-- ==========================================

CREATE TABLE ServiceParts
(
    ServiceID INT NOT NULL,

    PartID INT NOT NULL,

    Quantity INT NOT NULL,

    UnitPrice DECIMAL(10,2) NOT NULL,

    CONSTRAINT PK_ServiceParts
    PRIMARY KEY (ServiceID, PartID),

    CONSTRAINT FK_ServiceParts_ServiceRecords
    FOREIGN KEY (ServiceID)
    REFERENCES ServiceRecords(ServiceID),

    CONSTRAINT FK_ServiceParts_Parts
    FOREIGN KEY (PartID)
    REFERENCES Parts(PartID),

    CONSTRAINT CK_ServiceParts_Quantity
    CHECK (Quantity > 0),

    CONSTRAINT CK_ServiceParts_UnitPrice
    CHECK (UnitPrice >= 0)
);
GO

-- ==========================================
-- INDEX FOR SERVICE RECORDS
-- ==========================================

CREATE INDEX IX_ServiceRecords_VehicleID
ON ServiceRecords(VehicleID);
GO

USE AracSatisServis;
GO

SELECT name AS TableName
FROM sys.tables
WHERE name IN
(
    'Employees',
    'Parts',
    'ServiceRecords',
    'ServiceParts'
);

SELECT name AS IndexName
FROM sys.indexes
WHERE object_id = OBJECT_ID('dbo.ServiceRecords')
AND name = 'IX_ServiceRecords_VehicleID';