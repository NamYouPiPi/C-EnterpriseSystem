-- Drop existing procedures first
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sp_GetYesterdaySalesTotal]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Sp_GetYesterdaySalesTotal]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sp_GetTodayOrderCount]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Sp_GetTodayOrderCount]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sp_GetYesterdayOrderCount]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Sp_GetYesterdayOrderCount]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sp_GetTodayPaymentsTotal]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Sp_GetTodayPaymentsTotal]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sp_GetYesterdayPaymentsTotal]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Sp_GetYesterdayPaymentsTotal]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sp_GetTodayPaymentCount]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Sp_GetTodayPaymentCount]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sp_GetCountYesterDay]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Sp_GetCountYesterDay]
GO

-- Now create the procedures
CREATE PROCEDURE Sp_GetYesterdaySalesTotal
AS
BEGIN
    SELECT ISNULL(SUM(TotalAmount), 0) 
    FROM Sales 
    WHERE CAST(SaleDate AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE)
END
GO

CREATE PROCEDURE Sp_GetTodayOrderCount
AS
BEGIN
    SELECT COUNT(*) 
    FROM Sales 
    WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)
END
GO

CREATE PROCEDURE Sp_GetYesterdayOrderCount
AS
BEGIN
    SELECT COUNT(*) 
    FROM Sales 
    WHERE CAST(SaleDate AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE)
END
GO

CREATE PROCEDURE Sp_GetTodayPaymentsTotal
AS
BEGIN
    SELECT ISNULL(SUM(Amount), 0) 
    FROM Payment 
    WHERE CAST(PaymentDate AS DATE) = CAST(GETDATE() AS DATE) 
    AND Status = 'Completed'
END
GO

CREATE PROCEDURE Sp_GetYesterdayPaymentsTotal
AS
BEGIN
    SELECT ISNULL(SUM(Amount), 0) 
    FROM Payment 
    WHERE CAST(PaymentDate AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE) 
    AND Status = 'Completed'
END
GO

CREATE PROCEDURE Sp_GetTodayPaymentCount
AS
BEGIN
    SELECT COUNT(*) 
    FROM Payment 
    WHERE CAST(PaymentDate AS DATE) = CAST(GETDATE() AS DATE) 
    AND Status = 'Completed'
END
GO

CREATE PROCEDURE Sp_GetCountYesterDay
AS
BEGIN
    SELECT COUNT(*) 
    FROM Payment 
    WHERE CAST(PaymentDate AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE)
END
GO