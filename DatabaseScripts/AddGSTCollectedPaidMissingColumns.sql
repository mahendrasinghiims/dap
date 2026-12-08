-- Run this on SwiftIMSPark if GSTCollectedPaid fails with:
-- Invalid column name 'InvoiceGstAdjust' / 'PdiGstAdjust' / 'OtherGstAdjust'

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'InvoiceGstAdjust') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD InvoiceGstAdjust DECIMAL(18, 2) NULL;
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'PdiGstAdjust') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD PdiGstAdjust DECIMAL(18, 2) NULL;
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'OtherGstAdjust') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD OtherGstAdjust DECIMAL(18, 2) NULL;
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'TotalSales') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD TotalSales DECIMAL(18, 2) NULL;
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'TotalInvoiceAmount') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD TotalInvoiceAmount DECIMAL(18, 2) NULL;
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'GstPaidDate') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD GstPaidDate DATETIME NULL;
GO

IF COL_LENGTH('dbo.tbl_Invoice', 'IsGSTPaid') IS NULL
    ALTER TABLE dbo.tbl_Invoice ADD IsGSTPaid BIT NULL;
GO
