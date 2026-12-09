USE VehicleSalesAndServices;
GO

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
GO

CREATE UNIQUE INDEX UX_Users_EmployeeID
ON dbo.Users (EmployeeID)
WHERE EmployeeID IS NOT NULL;
GO