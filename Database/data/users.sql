/* =====================================================================
   MODULE : Users (Person 4)
   FILE   : Database/data/users.sql
   CONTENT: Admin + 2 sample users
   DEPENDS: Employees (data/service.sql, Person 3)

   SAMPLE LOGINS (school project, change them in a real system):
     Admin  / admin123  -> Admin, every permission
     ahmet  / sales123  -> Sales, read + insert + update (no delete)
     can    / tech123   -> Tech,  read only

   PASSWORDS ARE NEVER STORED AS TEXT. Only the SHA-256 hash is stored:
     CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'admin123'), 2)
   - N'...' (NVARCHAR) is hashed as UTF-16. The C# side must hash with
     Encoding.Unicode (also UTF-16) to get the same value.
   - Style 2 of CONVERT gives 64 hex characters without "0x".
   ===================================================================== */

USE VehicleSalesAndServices;
GO

-- Users has a filtered index (UX_Users_EmployeeID): writing to it needs
-- QUOTED_IDENTIFIER ON. SSMS and C# turn it on by default, sqlcmd does not.
SET QUOTED_IDENTIFIER ON;
GO


/* ---------------------------------------------------------------------
   ADMIN
   Not linked to an employee (EmployeeID NULL). Every permission = 1.
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'Admin')
BEGIN
    INSERT INTO dbo.Users
        (EmployeeID, Username, PasswordHash, Role, CanRead, CanInsert, CanUpdate, CanDelete, IsActive)
    VALUES
        (NULL, N'Admin', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'admin123'), 2),
         N'Admin', 1, 1, 1, 1, 1);
END;
GO


/* ---------------------------------------------------------------------
   SAMPLE USERS
   Linked to employees by Phone (IDs are not fixed, see data/sales.sql).
   UX_Users_EmployeeID: one employee can have only one user.
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'ahmet')
AND EXISTS    (SELECT 1 FROM dbo.Employees WHERE Phone = N'05551110001')
BEGIN
    INSERT INTO dbo.Users
        (EmployeeID, Username, PasswordHash, Role, CanRead, CanInsert, CanUpdate, CanDelete, IsActive)
    SELECT e.EmployeeID, N'ahmet', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'sales123'), 2),
           N'Sales', 1, 1, 1, 0, 1
    FROM dbo.Employees AS e
    WHERE e.Phone = N'05551110001';   -- Ahmet Yilmaz (Sales)
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'can')
AND EXISTS    (SELECT 1 FROM dbo.Employees WHERE Phone = N'05551110004')
BEGIN
    INSERT INTO dbo.Users
        (EmployeeID, Username, PasswordHash, Role, CanRead, CanInsert, CanUpdate, CanDelete, IsActive)
    SELECT e.EmployeeID, N'can', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'tech123'), 2),
           N'Tech', 1, 0, 0, 0, 1
    FROM dbo.Employees AS e
    WHERE e.Phone = N'05551110004';   -- Can Arslan (Technician)
END;
GO
