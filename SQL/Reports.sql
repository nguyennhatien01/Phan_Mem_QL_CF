-- Reports: Views and Stored Procedures for Revenue (Day / Month)
-- Run in SQL Server Management Studio against the QuanLyCafe database
-- This script creates two views and two stored procedures to query revenue by day and by month.
-- It also includes small seed scripts to create sample bills/billitems for testing.

-- Assumes tables: dbo.Bill(Id, TableId, DateCheckIn, DateCheckOut, Status)
--                 dbo.BillItem(Id, BillId, FoodId, Quantity, Price)
--                 dbo.Food(Id, Name, Price, Category)

SET NOCOUNT ON;
GO

USE [QuanLyCafe];
GO

-- ===== View: revenue per bill (line-level) =====
IF OBJECT_ID('dbo.vw_RevenuePerBillItem', 'V') IS NOT NULL
    DROP VIEW dbo.vw_RevenuePerBillItem;
GO

CREATE VIEW dbo.vw_RevenuePerBillItem
AS
SELECT
    bi.Id AS BillItemId,
    b.Id AS BillId,
    b.TableId,
    b.DateCheckIn,
    b.DateCheckOut,
    bi.FoodId,
    f.Name AS FoodName,
    bi.Quantity,
    bi.Price,
    CAST(bi.Quantity * bi.Price AS DECIMAL(18,2)) AS LineTotal
FROM dbo.BillItem bi
INNER JOIN dbo.Bill b ON bi.BillId = b.Id
LEFT JOIN dbo.Food f ON bi.FoodId = f.Id;
GO

-- ===== View: revenue aggregated by day =====
IF OBJECT_ID('dbo.vw_RevenueByDay', 'V') IS NOT NULL
    DROP VIEW dbo.vw_RevenueByDay;
GO

CREATE VIEW dbo.vw_RevenueByDay
AS
SELECT
    CONVERT(date, b.DateCheckOut) AS [Date],
    COUNT(DISTINCT b.Id) AS BillsCount,
    SUM(CAST(bi.Quantity * bi.Price AS DECIMAL(18,2))) AS Revenue
FROM dbo.Bill b
INNER JOIN dbo.BillItem bi ON bi.BillId = b.Id
WHERE b.DateCheckOut IS NOT NULL -- only closed/paid bills
GROUP BY CONVERT(date, b.DateCheckOut);
GO

-- ===== View: revenue aggregated by month =====
IF OBJECT_ID('dbo.vw_RevenueByMonth', 'V') IS NOT NULL
    DROP VIEW dbo.vw_RevenueByMonth;
GO

CREATE VIEW dbo.vw_RevenueByMonth
AS
SELECT
    YEAR(b.DateCheckOut) AS [Year],
    MONTH(b.DateCheckOut) AS [Month],
    COUNT(DISTINCT b.Id) AS BillsCount,
    SUM(CAST(bi.Quantity * bi.Price AS DECIMAL(18,2))) AS Revenue
FROM dbo.Bill b
INNER JOIN dbo.BillItem bi ON bi.BillId = b.Id
WHERE b.DateCheckOut IS NOT NULL
GROUP BY YEAR(b.DateCheckOut), MONTH(b.DateCheckOut);
GO

-- ===== Stored Procedure: Get revenue for a given day =====
IF OBJECT_ID('dbo.sp_GetRevenueByDay', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByDay;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByDay
    @Date DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        r.[Date],
        r.BillsCount,
        r.Revenue
    FROM dbo.vw_RevenueByDay r
    WHERE r.[Date] = @Date;
END;
GO

-- ===== Stored Procedure: Get revenue for a given month (year + month) =====
IF OBJECT_ID('dbo.sp_GetRevenueByMonth', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByMonth;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByMonth
    @Year INT,
    @Month INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        m.[Year],
        m.[Month],
        m.BillsCount,
        m.Revenue
    FROM dbo.vw_RevenueByMonth m
    WHERE m.[Year] = @Year AND m.[Month] = @Month;
END;
GO

-- ===== Sample usage =====
-- SELECT * FROM dbo.vw_RevenueByDay ORDER BY [Date] DESC;
-- EXEC dbo.sp_GetRevenueByDay @Date = '2026-01-10';
-- EXEC dbo.sp_GetRevenueByMonth @Year = 2026, @Month = 1;

-- ===== Optional: seed data for testing (uncomment to run) =====
-- NOTE: runs only if Food entries exist and will insert a few bills and items
-- BEGIN TRANSACTION;
-- -- Seed: create 10 sample bills across several dates for realistic testing
-- DECLARE @f1 INT = (SELECT TOP 1 Id FROM dbo.Food WHERE Name LIKE N'%Cà phê s?a%');
-- DECLARE @f2 INT = (SELECT TOP 1 Id FROM dbo.Food WHERE Name LIKE N'%Cà phê ðen%');
-- DECLARE @f3 INT = (SELECT TOP 1 Id FROM dbo.Food WHERE Name LIKE N'%B?c x?u%');
-- IF @f1 IS NULL SET @f1 = (SELECT TOP 1 Id FROM dbo.Food);
-- IF @f2 IS NULL SET @f2 = @f1;
-- IF @f3 IS NULL SET @f3 = @f1;
--
-- DECLARE @i INT = 1;
-- WHILE @i <= 10
-- BEGIN
--     DECLARE @t DATETIME = DATEADD(day, -(@i % 5), GETDATE());
--     INSERT INTO dbo.Bill(TableId, DateCheckOut, Status) VALUES ((@i % 8) + 1, @t, 1);
--     DECLARE @b INT = SCOPE_IDENTITY();
--     -- add 1-3 items per bill
--     INSERT INTO dbo.BillItem(BillId, FoodId, Quantity, Price) VALUES (@b, CASE WHEN @i % 3 = 0 THEN @f1 WHEN @i % 3 = 1 THEN @f2 ELSE @f3 END, 1 + (@i % 3), (SELECT Price FROM dbo.Food WHERE Id = CASE WHEN @i % 3 = 0 THEN @f1 WHEN @i % 3 = 1 THEN @f2 ELSE @f3 END));
--     IF @i % 2 = 0
--         INSERT INTO dbo.BillItem(BillId, FoodId, Quantity, Price) VALUES (@b, @f2, 1 + (@i % 2), (SELECT Price FROM dbo.Food WHERE Id = @f2));
--     SET @i = @i + 1;
-- END
-- COMMIT;
-- SELECT * FROM dbo.vw_RevenueByDay ORDER BY [Date] DESC;

-- End of script
