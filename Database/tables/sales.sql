/* =====================================================================
   MODULE : Sales (Customers + Sales)
   FILE   : Database/tables/sales.sql
   TABLES : Customers, Sales, DeletedCustomerRecords
   DEPENDS: Vehicles  (Database/tables/vehicles.sql,     Person 1)
            Employees (Database/tables/kisi3_tables.sql, Person 3)
   NOTE   : Sales has foreign keys to Vehicles and Employees, so this
            file must run AFTER those tables exist.
            The same tables are also in Database/tables/All_tables.sql
            (Person 4). Every CREATE here is guarded with
            IF OBJECT_ID(...) IS NULL / IF NOT EXISTS, so running this
            file after All_tables.sql (or twice) gives no error.
   ===================================================================== */

USE VehicleSalesAndServices;
GO


/* ---------------------------------------------------------------------
   CUSTOMERS
   One row per customer who buys a vehicle or brings one to service.
   IsActive lets us hide a customer without deleting the row.
   OBJECT_ID returns NULL when the table does not exist yet.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE Customers
(
    CustomerID  INT            IDENTITY(1,1) NOT NULL,
    FirstName   NVARCHAR(50)   NOT NULL,
    LastName    NVARCHAR(50)   NOT NULL,
    Phone       NVARCHAR(20)   NULL,
    Email       NVARCHAR(100)  NULL,
    City        NVARCHAR(50)   NULL,
    Address     NVARCHAR(200)  NULL,
    CreatedAt   DATETIME       NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT GETDATE(),
    IsActive    BIT            NOT NULL CONSTRAINT DF_Customers_IsActive  DEFAULT 1,

    CONSTRAINT PK_Customers PRIMARY KEY (CustomerID)
);
GO


/* ---------------------------------------------------------------------
   SALES
   Links a customer, a vehicle and the salesperson who sold it.
   UNIQUE on VehicleID: a vehicle can be sold only once.
   SalePrice may differ from Vehicles.ListPrice (discount, bargaining).
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
CREATE TABLE Sales
(
    SaleID       INT            IDENTITY(1,1) NOT NULL,
    CustomerID   INT            NOT NULL,
    VehicleID    INT            NOT NULL,
    EmployeeID   INT            NOT NULL,
    SaleDate     DATETIME       NOT NULL CONSTRAINT DF_Sales_SaleDate DEFAULT GETDATE(),
    SalePrice    DECIMAL(12,2)  NOT NULL,
    PaymentType  NVARCHAR(20)   NOT NULL,

    CONSTRAINT PK_Sales PRIMARY KEY (SaleID),

    CONSTRAINT FK_Sales_Customers
        FOREIGN KEY (CustomerID) REFERENCES Customers (CustomerID),

    CONSTRAINT FK_Sales_Vehicles
        FOREIGN KEY (VehicleID)  REFERENCES Vehicles  (VehicleID),

    CONSTRAINT FK_Sales_Employees
        FOREIGN KEY (EmployeeID) REFERENCES Employees (EmployeeID),

    CONSTRAINT UQ_Sales_VehicleID UNIQUE (VehicleID),

    CONSTRAINT CK_Sales_SalePrice CHECK (SalePrice > 0)
);
GO


/* ---------------------------------------------------------------------
   DELETED CUSTOMER RECORDS (archive)
   Filled by trg_Customers_Delete before a customer row is deleted.
   No foreign key on CustomerID on purpose: the original customer row
   no longer exists, but the archive row must stay.
   DeletedBy is NVARCHAR(128) because SUSER_SNAME() can return up to
   128 characters; a shorter column could make the delete fail.
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.DeletedCustomerRecords', N'U') IS NULL
CREATE TABLE DeletedCustomerRecords
(
    LogID       INT            IDENTITY(1,1) NOT NULL,
    CustomerID  INT            NOT NULL,
    FirstName   NVARCHAR(50)   NOT NULL,
    LastName    NVARCHAR(50)   NOT NULL,
    Phone       NVARCHAR(20)   NULL,
    Email       NVARCHAR(100)  NULL,
    City        NVARCHAR(50)   NULL,
    DeletedAt   DATETIME       NOT NULL CONSTRAINT DF_DeletedCustomerRecords_DeletedAt DEFAULT GETDATE(),
    DeletedBy   NVARCHAR(128)  NULL     CONSTRAINT DF_DeletedCustomerRecords_DeletedBy DEFAULT SUSER_SNAME(),

    CONSTRAINT PK_DeletedCustomerRecords PRIMARY KEY (LogID)
);
GO


/* ---------------------------------------------------------------------
   INDEX
   Speeds up sp_SearchCustomer (search by last name / first name).
   LastName comes first because users usually search by last name.
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = N'IX_Customers_LastName_FirstName'
                 AND object_id = OBJECT_ID(N'dbo.Customers'))
CREATE NONCLUSTERED INDEX IX_Customers_LastName_FirstName
    ON Customers (LastName, FirstName);
GO
