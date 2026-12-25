/* =====================================================================
   MODULE : Users (Person 4)
   FILE   : Database/tests/users.sql
   PURPOSE: Shows that sp_Login and the Users constraints work.
   SAFE   : Changes are made inside a transaction and ROLLED BACK.
   Run AFTER data/users.sql.
   ===================================================================== */

USE VehicleSalesAndServices;
GO

-- Users has a filtered index (UX_Users_EmployeeID): writing to it needs
-- QUOTED_IDENTIFIER ON. SSMS and C# turn it on by default, sqlcmd does not.
SET QUOTED_IDENTIFIER ON;
GO

SET NOCOUNT ON;

-- @PasswordHash = SHA-256 of the password (UTF-16), same as SecurityHelper in the C# app
PRINT N'TEST 1: Admin with the right password -> 1 row, every permission = 1';
EXEC dbo.sp_Login @Username = N'Admin', @PasswordHash = N'9D39DD891B174041B3488557421FAE0F8D551E1F612725717D820BDBB111530F';

PRINT N'TEST 2: Wrong password -> no row';
EXEC dbo.sp_Login @Username = N'Admin', @PasswordHash = N'F86287A349B9B294245C5D6BED107030BDE9854DF5C50A5A5FD81441C9B13301';

PRINT N'TEST 3: Sales user -> 1 row, CanDelete = 0';
EXEC dbo.sp_Login @Username = N'ahmet', @PasswordHash = N'224A6FC158E5393BC17BE55BA2D1760311386C73BF730C5C28C435F7C25336CD';
GO


/* ---------- TEST 4: inactive user cannot log in ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 4: Inactive user -> no row';
    UPDATE dbo.Users SET IsActive = 0 WHERE Username = N'can';
    EXEC dbo.sp_Login @Username = N'can', @PasswordHash = N'98DE2799B705312AADCE84D52FFDECAC24E138309D4B4B79F00DF18650B3C277';

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
GO


/* ---------- TEST 5: one employee cannot have two users ---------- */
BEGIN TRANSACTION;

    PRINT N'TEST 5: A second user for the same employee should fail (UX_Users_EmployeeID)';
    BEGIN TRY
        INSERT INTO dbo.Users (EmployeeID, Username, PasswordHash, Role, CanRead)
        SELECT EmployeeID, N'ahmet2', N'x', N'Sales', 1
        FROM dbo.Users WHERE Username = N'ahmet';
        PRINT N'   FAILED: the second user was accepted!';
    END TRY
    BEGIN CATCH
        PRINT N'   PASSED, expected error: ' + ERROR_MESSAGE();
    END CATCH;

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
GO

PRINT N'Done. All test changes were rolled back (ROLLBACK).';
GO
