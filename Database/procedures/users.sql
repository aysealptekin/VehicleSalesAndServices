/* =====================================================================
   MODULE    : Users (Person 4)
   FILE      : Database/procedures/users.sql
   PROCEDURES: sp_Login (checks username + password for frmLogin)
   DEPENDS   : Users
   ===================================================================== */

USE VehicleSalesAndServices;
GO


/* ---------------------------------------------------------------------
   sp_Login
   Returns ONE row (the user and the permissions) when the username and
   password are correct and the user is active; otherwise NO row.
   The C# side fills CurrentUser from this row, or shows
   "Wrong username or password" when no row comes back.
   - The password is hashed here with the same formula as data/users.sql
     and frmUsers (SHA-256 of the UTF-16 text, 64 hex characters).
   - UPPER on both sides: hex can be written as "AB" or "ab"; the
     comparison should not depend on the database collation.
   - The same message for "no such user" and "wrong password" is on
     purpose: it does not tell an attacker which usernames exist.

   Example:
     EXEC dbo.sp_Login @Username = N'Admin', @Password = N'admin123';
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Login
    @Username NVARCHAR(50),
    @PasswordHash NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        UserID,
        EmployeeID,
        Username,
        Role,
        CanRead,
        CanInsert,
        CanUpdate,
        CanDelete
    FROM dbo.Users
    WHERE Username = @Username
      AND IsActive = 1
      AND UPPER(PasswordHash) = UPPER(@PasswordHash);
END;
GO
