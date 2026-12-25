
USE VehicleSalesAndServices;
GO

-- ==========================================
-- PERSON 3: SERVICE PARTS STOCK TRIGGER
-- Automatically decreases stock after INSERT
-- ==========================================

CREATE OR ALTER TRIGGER dbo.trg_ServiceParts_Insert
ON dbo.ServiceParts
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- STEP 1: Check whether sufficient stock exists

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Parts AS p
        INNER JOIN
        (
            SELECT PartID, SUM(Quantity) AS TotalQuantity
            FROM inserted
            GROUP BY PartID
        ) AS i
            ON p.PartID = i.PartID
        WHERE p.StockQty < i.TotalQuantity
    )
    BEGIN
        RAISERROR(N'Not enough stock for this part.', 16, 1);

        ROLLBACK TRANSACTION;

        RETURN;
    END;

    -- STEP 2: Decrease stock quantities

    UPDATE p
    SET p.StockQty = p.StockQty - i.TotalQuantity
    FROM dbo.Parts AS p
    INNER JOIN
    (
        SELECT PartID, SUM(Quantity) AS TotalQuantity
        FROM inserted
        GROUP BY PartID
    ) AS i
        ON p.PartID = i.PartID;

END;
GO

-- ==========================================
-- Gives the stock back after a DELETE
-- 'deleted' = the removed ServiceParts rows
-- ==========================================

CREATE OR ALTER TRIGGER dbo.trg_ServiceParts_Delete
ON dbo.ServiceParts
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- SUM + GROUP BY: the same part can be deleted from more than one service
    UPDATE p
    SET p.StockQty = p.StockQty + d.TotalQuantity
    FROM dbo.Parts AS p
    INNER JOIN
    (
        SELECT PartID, SUM(Quantity) AS TotalQuantity
        FROM deleted
        GROUP BY PartID
    ) AS d
        ON p.PartID = d.PartID;

END;
GO
