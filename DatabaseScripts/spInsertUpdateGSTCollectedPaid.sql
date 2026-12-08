IF OBJECT_ID('dbo.tbl_GSTCollectedPaid', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_GSTCollectedPaid
    (
        ID DECIMAL(18, 0) IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        CompanyName NVARCHAR(200) NULL,
        SiteCode NVARCHAR(500) NULL,
        FromDate DATETIME NULL,
        ToDate DATETIME NULL,
        MonthNo INT NULL,
        MonthName NVARCHAR(50) NULL,
        IsMonthly BIT NULL,
        SalesGstCollected DECIMAL(18, 2) NULL,
        PdiGstCollectedReceived DECIMAL(18, 2) NULL,
        OtherGstReceived DECIMAL(18, 2) NULL,
        TotalGstReceived DECIMAL(18, 2) NULL,
        InvoiceGstPaid DECIMAL(18, 2) NULL,
        PdiGstPaid DECIMAL(18, 2) NULL,
        OtherGstPaid DECIMAL(18, 2) NULL,
        TotalGstPaid DECIMAL(18, 2) NULL,
        TotalGstPayable DECIMAL(18, 2) NULL,
        Adjustment DECIMAL(18, 2) NULL,
        NetGstPayable DECIMAL(18, 2) NULL,
        IsSubmitted BIT NULL,
        InitiateBy NVARCHAR(100) NULL,
        Remarks NVARCHAR(500) NULL,
        TotalSales DECIMAL(18, 2) NULL,
        TotalInvoiceAmount DECIMAL(18, 2) NULL,
        GstPaidDate DATETIME NULL,
        CreatedDate DATETIME NULL DEFAULT(GETDATE()),
        UpdatedDate DATETIME NULL
    );
END
GO

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.tbl_GSTCollectedPaid')
      AND name = 'SiteCode'
      AND max_length < 1000
)
BEGIN
    ALTER TABLE dbo.tbl_GSTCollectedPaid ALTER COLUMN SiteCode NVARCHAR(500) NULL;
END
GO

IF OBJECT_ID('dbo.tbl_GSTCollectedPaidInvoice', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_GSTCollectedPaidInvoice
    (
        ID DECIMAL(18, 0) IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        GSTCollectedPaidID DECIMAL(18, 0) NOT NULL,
        InvoiceID DECIMAL(12, 0) NOT NULL,
        SiteId VARCHAR(50) NULL,
        InvoiceDate DATETIME NULL,
        InvoiceNo VARCHAR(50) NULL,
        InvoiceGSTAmount DECIMAL(12, 2) NULL,
        PaidGSTAmount DECIMAL(12, 2) NULL,
        CreatedDate DATETIME NULL DEFAULT(GETDATE())
    );

    CREATE INDEX IX_GSTCollectedPaidInvoice_GSTId
        ON dbo.tbl_GSTCollectedPaidInvoice (GSTCollectedPaidID);

    CREATE INDEX IX_GSTCollectedPaidInvoice_InvoiceID
        ON dbo.tbl_GSTCollectedPaidInvoice (InvoiceID);
END
GO

IF COL_LENGTH('dbo.tbl_Invoice', 'IsGSTPaid') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_Invoice ADD IsGSTPaid BIT NULL;
END
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'InvoiceGstAdjust') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD InvoiceGstAdjust DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'PdiGstAdjust') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD PdiGstAdjust DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'OtherGstAdjust') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD OtherGstAdjust DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'TotalSales') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD TotalSales DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'TotalInvoiceAmount') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD TotalInvoiceAmount DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'GstPaidDate') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD GstPaidDate DATETIME NULL;
END
GO

IF OBJECT_ID('dbo.spInsertUpdateGSTCollectedPaid', 'P') IS NOT NULL
    DROP PROCEDURE dbo.spInsertUpdateGSTCollectedPaid;
GO

CREATE PROCEDURE dbo.spInsertUpdateGSTCollectedPaid
    @ProcId INT,
    @ID DECIMAL(18, 0),
    @CompanyName NVARCHAR(200),
    @SiteCode NVARCHAR(500),
    @FromDate DATETIME,
    @ToDate DATETIME,
    @MonthNo INT,
    @MonthName NVARCHAR(50),
    @IsMonthly BIT,
    @SalesGstCollected DECIMAL(18, 2),
    @PdiGstCollectedReceived DECIMAL(18, 2),
    @OtherGstReceived DECIMAL(18, 2),
    @TotalGstReceived DECIMAL(18, 2),
    @InvoiceGstPaid DECIMAL(18, 2),
    @PdiGstPaid DECIMAL(18, 2),
    @OtherGstPaid DECIMAL(18, 2),
    @TotalGstPaid DECIMAL(18, 2),
    @TotalGstPayable DECIMAL(18, 2),
    @Adjustment DECIMAL(18, 2),
    @NetGstPayable DECIMAL(18, 2),
    @IsSubmitted BIT,
    @InitiateBy NVARCHAR(100),
    @Remarks NVARCHAR(500),
    @InvoiceGstAdjust DECIMAL(18, 2) = 0,
    @PdiGstAdjust DECIMAL(18, 2) = 0,
    @OtherGstAdjust DECIMAL(18, 2) = 0,
    @TotalSales DECIMAL(18, 2) = 0,
    @TotalInvoiceAmount DECIMAL(18, 2) = 0,
    @GstPaidDate DATETIME = NULL,
    @Message NVARCHAR(255) OUTPUT,
    @OutID DECIMAL(18, 0) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @GSTId DECIMAL(18, 0);

    /* Split comma-separated site codes into a table variable */
    DECLARE @Sites TABLE (SiteCode VARCHAR(50) PRIMARY KEY);
    DECLARE @xml XML = CAST('<i>' + REPLACE(ISNULL(@SiteCode, ''), ',', '</i><i>') + '</i>' AS XML);

    INSERT INTO @Sites (SiteCode)
    SELECT DISTINCT LTRIM(RTRIM(T.c.value('.', 'VARCHAR(50)')))
    FROM @xml.nodes('/i') T(c)
    WHERE LTRIM(RTRIM(T.c.value('.', 'VARCHAR(50)'))) <> '';

    /* Persist filtered invoices and mark tbl_Invoice.IsGSTPaid */
    DECLARE @SaveInvoices BIT = 0;

    IF @ProcId = 1
    BEGIN
        DECLARE @ExistingId DECIMAL(18, 0);

        SELECT TOP 1 @ExistingId = ID
        FROM dbo.tbl_GSTCollectedPaid
        WHERE SiteCode = @SiteCode
          AND CONVERT(DATE, FromDate) = CONVERT(DATE, @FromDate)
          AND CONVERT(DATE, ToDate) = CONVERT(DATE, @ToDate)
        ORDER BY ID ASC;

        IF @ExistingId IS NOT NULL
        BEGIN
            UPDATE dbo.tbl_GSTCollectedPaid
            SET
                CompanyName = @CompanyName,
                SiteCode = @SiteCode,
                FromDate = @FromDate,
                ToDate = @ToDate,
                MonthNo = @MonthNo,
                MonthName = @MonthName,
                IsMonthly = @IsMonthly,
                SalesGstCollected = @SalesGstCollected,
                PdiGstCollectedReceived = @PdiGstCollectedReceived,
                OtherGstReceived = @OtherGstReceived,
                TotalGstReceived = @TotalGstReceived,
                InvoiceGstPaid = @InvoiceGstPaid,
                PdiGstPaid = @PdiGstPaid,
                OtherGstPaid = @OtherGstPaid,
                TotalGstPaid = @TotalGstPaid,
                TotalGstPayable = @TotalGstPayable,
                Adjustment = @Adjustment,
                NetGstPayable = @NetGstPayable,
                IsSubmitted = @IsSubmitted,
                InitiateBy = @InitiateBy,
                Remarks = @Remarks,
                InvoiceGstAdjust = @InvoiceGstAdjust,
                PdiGstAdjust = @PdiGstAdjust,
                OtherGstAdjust = @OtherGstAdjust,
                TotalSales = @TotalSales,
                TotalInvoiceAmount = @TotalInvoiceAmount,
                GstPaidDate = @GstPaidDate,
                UpdatedDate = GETDATE()
            WHERE ID = @ExistingId;

            SET @GSTId = @ExistingId;
            SET @OutID = @ExistingId;
            SET @SaveInvoices = 1;
            SET @Message = '2';
        END
        ELSE IF EXISTS (
            SELECT 1
            FROM dbo.tbl_GSTCollectedPaid
            WHERE SiteCode = @SiteCode
              AND ISNULL(IsSubmitted, 0) = 1
              AND CONVERT(DATE, @FromDate) <= CONVERT(DATE, ToDate)
              AND CONVERT(DATE, @ToDate) >= CONVERT(DATE, FromDate)
        )
        BEGIN
            SET @Message = '4';
            SET @OutID = 0;
            RETURN;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.tbl_GSTCollectedPaid
            (
                CompanyName, SiteCode, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
                SalesGstCollected, PdiGstCollectedReceived, OtherGstReceived, TotalGstReceived,
                InvoiceGstPaid, PdiGstPaid, OtherGstPaid, TotalGstPaid, TotalGstPayable,
                Adjustment, NetGstPayable, IsSubmitted, InitiateBy, Remarks,
                InvoiceGstAdjust, PdiGstAdjust, OtherGstAdjust, TotalSales, TotalInvoiceAmount, GstPaidDate, CreatedDate
            )
            VALUES
            (
                @CompanyName, @SiteCode, @FromDate, @ToDate, @MonthNo, @MonthName, @IsMonthly,
                @SalesGstCollected, @PdiGstCollectedReceived, @OtherGstReceived, @TotalGstReceived,
                @InvoiceGstPaid, @PdiGstPaid, @OtherGstPaid, @TotalGstPaid, @TotalGstPayable,
                @Adjustment, @NetGstPayable, @IsSubmitted, @InitiateBy, @Remarks,
                @InvoiceGstAdjust, @PdiGstAdjust, @OtherGstAdjust, @TotalSales, @TotalInvoiceAmount, @GstPaidDate, GETDATE()
            );

            SET @GSTId = SCOPE_IDENTITY();
            SET @OutID = @GSTId;
            SET @SaveInvoices = 1;
            SET @Message = '1';
        END
    END
    ELSE IF @ProcId = 2
    BEGIN
        SELECT TOP 1 ID
        FROM dbo.tbl_GSTCollectedPaid
        WHERE SiteCode = @SiteCode
          AND CONVERT(DATE, FromDate) = CONVERT(DATE, @FromDate)
          AND CONVERT(DATE, ToDate) = CONVERT(DATE, @ToDate)
        ORDER BY ID DESC;

        SET @Message = '';
        SET @OutID = 0;
        RETURN;
    END
    ELSE IF @ProcId = 3
    BEGIN
        SELECT
            ID, CompanyName, SiteCode, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
            SalesGstCollected, PdiGstCollectedReceived, OtherGstReceived, TotalGstReceived,
            InvoiceGstPaid, PdiGstPaid, OtherGstPaid, TotalGstPaid, TotalGstPayable,
            Adjustment, NetGstPayable, IsSubmitted, InitiateBy, Remarks,
            ISNULL(InvoiceGstAdjust, 0) AS InvoiceGstAdjust,
            ISNULL(PdiGstAdjust, 0) AS PdiGstAdjust,
            ISNULL(OtherGstAdjust, 0) AS OtherGstAdjust,
            ISNULL(TotalSales, 0) AS TotalSales,
            ISNULL(TotalInvoiceAmount, 0) AS TotalInvoiceAmount,
            GstPaidDate
        FROM dbo.tbl_GSTCollectedPaid
        WHERE ID = @ID;

        SET @Message = '';
        SET @OutID = @ID;
        RETURN;
    END
    ELSE IF @ProcId = 4
    BEGIN
        UPDATE dbo.tbl_GSTCollectedPaid
        SET
            CompanyName = @CompanyName,
            SiteCode = @SiteCode,
            FromDate = @FromDate,
            ToDate = @ToDate,
            MonthNo = @MonthNo,
            MonthName = @MonthName,
            IsMonthly = @IsMonthly,
            SalesGstCollected = @SalesGstCollected,
            PdiGstCollectedReceived = @PdiGstCollectedReceived,
            OtherGstReceived = @OtherGstReceived,
            TotalGstReceived = @TotalGstReceived,
            InvoiceGstPaid = @InvoiceGstPaid,
            PdiGstPaid = @PdiGstPaid,
            OtherGstPaid = @OtherGstPaid,
            TotalGstPaid = @TotalGstPaid,
            TotalGstPayable = @TotalGstPayable,
            Adjustment = @Adjustment,
            NetGstPayable = @NetGstPayable,
            IsSubmitted = @IsSubmitted,
            InitiateBy = @InitiateBy,
            Remarks = @Remarks,
            InvoiceGstAdjust = @InvoiceGstAdjust,
            PdiGstAdjust = @PdiGstAdjust,
            OtherGstAdjust = @OtherGstAdjust,
            TotalSales = @TotalSales,
            TotalInvoiceAmount = @TotalInvoiceAmount,
            GstPaidDate = @GstPaidDate,
            UpdatedDate = GETDATE()
        WHERE ID = @ID;

        SET @GSTId = @ID;
        SET @OutID = @ID;
        SET @SaveInvoices = 1;
        SET @Message = '2';
    END
    ELSE IF @ProcId = 5
    BEGIN
        SELECT TOP 1
            ID, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
            Adjustment, IsSubmitted
        FROM dbo.tbl_GSTCollectedPaid
        WHERE SiteCode = @SiteCode
          AND ISNULL(IsSubmitted, 0) = 1
          AND CONVERT(DATE, @FromDate) <= CONVERT(DATE, ToDate)
          AND CONVERT(DATE, @ToDate) >= CONVERT(DATE, FromDate)
        ORDER BY ID DESC;

        SET @Message = '';
        SET @OutID = 0;
        RETURN;
    END
    ELSE
    BEGIN
        SET @Message = 'Invalid ProcId';
        SET @OutID = 0;
        RETURN;
    END

    IF @SaveInvoices = 1 AND @GSTId IS NOT NULL AND @GSTId > 0
    BEGIN
        /* Clear previous snapshot for this GST entry and unmark those invoices */
        IF EXISTS (SELECT 1 FROM dbo.tbl_GSTCollectedPaidInvoice WHERE GSTCollectedPaidID = @GSTId)
        BEGIN
            UPDATE i
            SET i.IsGSTPaid = 0
            FROM dbo.tbl_Invoice i
            INNER JOIN dbo.tbl_GSTCollectedPaidInvoice g ON g.InvoiceID = i.InvoiceID
            WHERE g.GSTCollectedPaidID = @GSTId;

            DELETE FROM dbo.tbl_GSTCollectedPaidInvoice
            WHERE GSTCollectedPaidID = @GSTId;
        END

        /* Save filtered invoice list for selected site(s) + date range */
        INSERT INTO dbo.tbl_GSTCollectedPaidInvoice
        (
            GSTCollectedPaidID,
            InvoiceID,
            SiteId,
            InvoiceDate,
            InvoiceNo,
            InvoiceGSTAmount,
            PaidGSTAmount,
            CreatedDate
        )
        /* Same invoice set as Invoice Report (Invoice.aspx) / GSTCollectedPaidReport */
        SELECT
            @GSTId,
            inv.InvoiceID,
            inv.SiteId,
            inv.InvoiceDate,
            inv.InvoiceNo,
            inv.InvoiceGSTAmount,
            inv.InvoiceGSTAmount,
            GETDATE()
        FROM dbo.tbl_Invoice inv
        INNER JOIN @Sites s ON s.SiteCode = inv.SiteId
        INNER JOIN dbo.tbl_Vendor v ON v.VendorID = inv.VendorID
        INNER JOIN dbo.ModeOfPayment mop ON mop.ModeOfPaymentID = v.MOPID
        INNER JOIN dbo.tbl_EODFile e
            ON e.PhysicalName = inv.InvoiceFileName
           AND e.siteid = inv.siteid
           AND CONVERT(DATE, e.InitDate) = CONVERT(DATE, inv.InvoiceDate)
        WHERE e.SaleType = 'Purchase/Invoice'
          AND CONVERT(DATE, inv.InvoiceDate) >= CONVERT(DATE, @FromDate)
          AND CONVERT(DATE, inv.InvoiceDate) <= CONVERT(DATE, @ToDate)
          AND ISNULL(inv.IsGSTPaid, 0) = 0
          AND ISNULL(inv.InvoiceGSTAmount, 0) <> 0;

        /* Mark invoices as GST paid to govt */
        UPDATE i
        SET i.IsGSTPaid = 1
        FROM dbo.tbl_Invoice i
        INNER JOIN dbo.tbl_GSTCollectedPaidInvoice g ON g.InvoiceID = i.InvoiceID
        WHERE g.GSTCollectedPaidID = @GSTId;
    END
END
GO
