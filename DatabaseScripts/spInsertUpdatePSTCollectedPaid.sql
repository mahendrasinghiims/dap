IF OBJECT_ID('dbo.tbl_PSTCollectedPaid', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_PSTCollectedPaid
    (
        ID DECIMAL(18, 0) IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        CompanyName NVARCHAR(200) NULL,
        SiteCode NVARCHAR(500) NULL,
        FromDate DATETIME NULL,
        ToDate DATETIME NULL,
        MonthNo INT NULL,
        MonthName NVARCHAR(50) NULL,
        IsMonthly BIT NULL,
        SalesPstCollected DECIMAL(18, 2) NULL,
        PdiPstCollectedReceived DECIMAL(18, 2) NULL,
        OtherPstReceived DECIMAL(18, 2) NULL,
        TotalPstReceived DECIMAL(18, 2) NULL,
        InvoicePstPaid DECIMAL(18, 2) NULL,
        PdiPstPaid DECIMAL(18, 2) NULL,
        OtherPstPaid DECIMAL(18, 2) NULL,
        TotalPstPaid DECIMAL(18, 2) NULL,
        TotalPstPayable DECIMAL(18, 2) NULL,
        Adjustment DECIMAL(18, 2) NULL,
        NetPstPayable DECIMAL(18, 2) NULL,
        IsSubmitted BIT NULL,
        InitiateBy NVARCHAR(100) NULL,
        Remarks NVARCHAR(500) NULL,
        TotalSales DECIMAL(18, 2) NULL,
        TotalInvoiceAmount DECIMAL(18, 2) NULL,
        PstPaidDate DATETIME NULL,
        CreatedDate DATETIME NULL DEFAULT(GETDATE()),
        UpdatedDate DATETIME NULL
    );
END
GO

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.tbl_PSTCollectedPaid')
      AND name = 'SiteCode'
      AND max_length < 1000
)
BEGIN
    ALTER TABLE dbo.tbl_PSTCollectedPaid ALTER COLUMN SiteCode NVARCHAR(500) NULL;
END
GO

IF OBJECT_ID('dbo.tbl_PSTCollectedPaidInvoice', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_PSTCollectedPaidInvoice
    (
        ID DECIMAL(18, 0) IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        PSTCollectedPaidID DECIMAL(18, 0) NOT NULL,
        InvoiceID DECIMAL(12, 0) NOT NULL,
        SiteId VARCHAR(50) NULL,
        InvoiceDate DATETIME NULL,
        InvoiceNo VARCHAR(50) NULL,
        InvoicePSTAmount DECIMAL(12, 2) NULL,
        PaidPSTAmount DECIMAL(12, 2) NULL,
        CreatedDate DATETIME NULL DEFAULT(GETDATE())
    );

    CREATE INDEX IX_PSTCollectedPaidInvoice_PSTId
        ON dbo.tbl_PSTCollectedPaidInvoice (PSTCollectedPaidID);

    CREATE INDEX IX_PSTCollectedPaidInvoice_InvoiceID
        ON dbo.tbl_PSTCollectedPaidInvoice (InvoiceID);
END
GO

IF COL_LENGTH('dbo.tbl_Invoice', 'IsPSTPaid') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_Invoice ADD IsPSTPaid BIT NULL;
END
GO

IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'InvoicePstAdjust') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD InvoicePstAdjust DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'PdiPstAdjust') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD PdiPstAdjust DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'OtherPstAdjust') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD OtherPstAdjust DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'TotalSales') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD TotalSales DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'TotalInvoiceAmount') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD TotalInvoiceAmount DECIMAL(18, 2) NULL;
END
GO

IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'PstPaidDate') IS NULL
BEGIN
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD PstPaidDate DATETIME NULL;
END
GO

IF OBJECT_ID('dbo.spInsertUpdatePSTCollectedPaid', 'P') IS NOT NULL
    DROP PROCEDURE dbo.spInsertUpdatePSTCollectedPaid;
GO

CREATE PROCEDURE dbo.spInsertUpdatePSTCollectedPaid
    @ProcId INT,
    @ID DECIMAL(18, 0),
    @CompanyName NVARCHAR(200),
    @SiteCode NVARCHAR(500),
    @FromDate DATETIME,
    @ToDate DATETIME,
    @MonthNo INT,
    @MonthName NVARCHAR(50),
    @IsMonthly BIT,
    @SalesPstCollected DECIMAL(18, 2),
    @PdiPstCollectedReceived DECIMAL(18, 2),
    @OtherPstReceived DECIMAL(18, 2),
    @TotalPstReceived DECIMAL(18, 2),
    @InvoicePstPaid DECIMAL(18, 2),
    @PdiPstPaid DECIMAL(18, 2),
    @OtherPstPaid DECIMAL(18, 2),
    @TotalPstPaid DECIMAL(18, 2),
    @TotalPstPayable DECIMAL(18, 2),
    @Adjustment DECIMAL(18, 2),
    @NetPstPayable DECIMAL(18, 2),
    @IsSubmitted BIT,
    @InitiateBy NVARCHAR(100),
    @Remarks NVARCHAR(500),
    @InvoicePstAdjust DECIMAL(18, 2) = 0,
    @PdiPstAdjust DECIMAL(18, 2) = 0,
    @OtherPstAdjust DECIMAL(18, 2) = 0,
    @TotalSales DECIMAL(18, 2) = 0,
    @TotalInvoiceAmount DECIMAL(18, 2) = 0,
    @PstPaidDate DATETIME = NULL,
    @Message NVARCHAR(255) OUTPUT,
    @OutID DECIMAL(18, 0) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @PSTId DECIMAL(18, 0);

    /* Split comma-separated site codes into a table variable */
    DECLARE @Sites TABLE (SiteCode VARCHAR(50) PRIMARY KEY);
    DECLARE @xml XML = CAST('<i>' + REPLACE(ISNULL(@SiteCode, ''), ',', '</i><i>') + '</i>' AS XML);

    INSERT INTO @Sites (SiteCode)
    SELECT DISTINCT LTRIM(RTRIM(T.c.value('.', 'VARCHAR(50)')))
    FROM @xml.nodes('/i') T(c)
    WHERE LTRIM(RTRIM(T.c.value('.', 'VARCHAR(50)'))) <> '';

    /* Persist filtered invoices and mark tbl_Invoice.IsPSTPaid */
    DECLARE @SaveInvoices BIT = 0;

    IF @ProcId = 1
    BEGIN
        DECLARE @ExistingId DECIMAL(18, 0);

        SELECT TOP 1 @ExistingId = ID
        FROM dbo.tbl_PSTCollectedPaid
        WHERE SiteCode = @SiteCode
          AND CONVERT(DATE, FromDate) = CONVERT(DATE, @FromDate)
          AND CONVERT(DATE, ToDate) = CONVERT(DATE, @ToDate)
        ORDER BY ID ASC;

        IF @ExistingId IS NOT NULL
        BEGIN
            UPDATE dbo.tbl_PSTCollectedPaid
            SET
                CompanyName = @CompanyName,
                SiteCode = @SiteCode,
                FromDate = @FromDate,
                ToDate = @ToDate,
                MonthNo = @MonthNo,
                MonthName = @MonthName,
                IsMonthly = @IsMonthly,
                SalesPstCollected = @SalesPstCollected,
                PdiPstCollectedReceived = @PdiPstCollectedReceived,
                OtherPstReceived = @OtherPstReceived,
                TotalPstReceived = @TotalPstReceived,
                InvoicePstPaid = @InvoicePstPaid,
                PdiPstPaid = @PdiPstPaid,
                OtherPstPaid = @OtherPstPaid,
                TotalPstPaid = @TotalPstPaid,
                TotalPstPayable = @TotalPstPayable,
                Adjustment = @Adjustment,
                NetPstPayable = @NetPstPayable,
                IsSubmitted = @IsSubmitted,
                InitiateBy = @InitiateBy,
                Remarks = @Remarks,
                InvoicePstAdjust = @InvoicePstAdjust,
                PdiPstAdjust = @PdiPstAdjust,
                OtherPstAdjust = @OtherPstAdjust,
                TotalSales = @TotalSales,
                TotalInvoiceAmount = @TotalInvoiceAmount,
                PstPaidDate = @PstPaidDate,
                UpdatedDate = GETDATE()
            WHERE ID = @ExistingId;

            SET @PSTId = @ExistingId;
            SET @OutID = @ExistingId;
            SET @SaveInvoices = 1;
            SET @Message = '2';
        END
        ELSE IF EXISTS (
            SELECT 1
            FROM dbo.tbl_PSTCollectedPaid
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
            INSERT INTO dbo.tbl_PSTCollectedPaid
            (
                CompanyName, SiteCode, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
                SalesPstCollected, PdiPstCollectedReceived, OtherPstReceived, TotalPstReceived,
                InvoicePstPaid, PdiPstPaid, OtherPstPaid, TotalPstPaid, TotalPstPayable,
                Adjustment, NetPstPayable, IsSubmitted, InitiateBy, Remarks,
                InvoicePstAdjust, PdiPstAdjust, OtherPstAdjust, TotalSales, TotalInvoiceAmount, PstPaidDate, CreatedDate
            )
            VALUES
            (
                @CompanyName, @SiteCode, @FromDate, @ToDate, @MonthNo, @MonthName, @IsMonthly,
                @SalesPstCollected, @PdiPstCollectedReceived, @OtherPstReceived, @TotalPstReceived,
                @InvoicePstPaid, @PdiPstPaid, @OtherPstPaid, @TotalPstPaid, @TotalPstPayable,
                @Adjustment, @NetPstPayable, @IsSubmitted, @InitiateBy, @Remarks,
                @InvoicePstAdjust, @PdiPstAdjust, @OtherPstAdjust, @TotalSales, @TotalInvoiceAmount, @PstPaidDate, GETDATE()
            );

            SET @PSTId = SCOPE_IDENTITY();
            SET @OutID = @PSTId;
            SET @SaveInvoices = 1;
            SET @Message = '1';
        END
    END
    ELSE IF @ProcId = 2
    BEGIN
        SELECT TOP 1 ID
        FROM dbo.tbl_PSTCollectedPaid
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
            SalesPstCollected, PdiPstCollectedReceived, OtherPstReceived, TotalPstReceived,
            InvoicePstPaid, PdiPstPaid, OtherPstPaid, TotalPstPaid, TotalPstPayable,
            Adjustment, NetPstPayable, IsSubmitted, InitiateBy, Remarks,
            ISNULL(InvoicePstAdjust, 0) AS InvoicePstAdjust,
            ISNULL(PdiPstAdjust, 0) AS PdiPstAdjust,
            ISNULL(OtherPstAdjust, 0) AS OtherPstAdjust,
            ISNULL(TotalSales, 0) AS TotalSales,
            ISNULL(TotalInvoiceAmount, 0) AS TotalInvoiceAmount,
            PstPaidDate
        FROM dbo.tbl_PSTCollectedPaid
        WHERE ID = @ID;

        SET @Message = '';
        SET @OutID = @ID;
        RETURN;
    END
    ELSE IF @ProcId = 4
    BEGIN
        UPDATE dbo.tbl_PSTCollectedPaid
        SET
            CompanyName = @CompanyName,
            SiteCode = @SiteCode,
            FromDate = @FromDate,
            ToDate = @ToDate,
            MonthNo = @MonthNo,
            MonthName = @MonthName,
            IsMonthly = @IsMonthly,
            SalesPstCollected = @SalesPstCollected,
            PdiPstCollectedReceived = @PdiPstCollectedReceived,
            OtherPstReceived = @OtherPstReceived,
            TotalPstReceived = @TotalPstReceived,
            InvoicePstPaid = @InvoicePstPaid,
            PdiPstPaid = @PdiPstPaid,
            OtherPstPaid = @OtherPstPaid,
            TotalPstPaid = @TotalPstPaid,
            TotalPstPayable = @TotalPstPayable,
            Adjustment = @Adjustment,
            NetPstPayable = @NetPstPayable,
            IsSubmitted = @IsSubmitted,
            InitiateBy = @InitiateBy,
            Remarks = @Remarks,
            InvoicePstAdjust = @InvoicePstAdjust,
            PdiPstAdjust = @PdiPstAdjust,
            OtherPstAdjust = @OtherPstAdjust,
            TotalSales = @TotalSales,
            TotalInvoiceAmount = @TotalInvoiceAmount,
            PstPaidDate = @PstPaidDate,
            UpdatedDate = GETDATE()
        WHERE ID = @ID;

        SET @PSTId = @ID;
        SET @OutID = @ID;
        SET @SaveInvoices = 1;
        SET @Message = '2';
    END
    ELSE IF @ProcId = 5
    BEGIN
        SELECT TOP 1
            ID, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
            Adjustment, IsSubmitted
        FROM dbo.tbl_PSTCollectedPaid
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

    IF @SaveInvoices = 1 AND @PSTId IS NOT NULL AND @PSTId > 0
    BEGIN
        /* Clear previous snapshot for this PST entry and unmark those invoices */
        IF EXISTS (SELECT 1 FROM dbo.tbl_PSTCollectedPaidInvoice WHERE PSTCollectedPaidID = @PSTId)
        BEGIN
            UPDATE i
            SET i.IsPSTPaid = 0
            FROM dbo.tbl_Invoice i
            INNER JOIN dbo.tbl_PSTCollectedPaidInvoice g ON g.InvoiceID = i.InvoiceID
            WHERE g.PSTCollectedPaidID = @PSTId;

            DELETE FROM dbo.tbl_PSTCollectedPaidInvoice
            WHERE PSTCollectedPaidID = @PSTId;
        END

        /* Save filtered invoice list for selected site(s) + date range */
        INSERT INTO dbo.tbl_PSTCollectedPaidInvoice
        (
            PSTCollectedPaidID,
            InvoiceID,
            SiteId,
            InvoiceDate,
            InvoiceNo,
            InvoicePSTAmount,
            PaidPSTAmount,
            CreatedDate
        )
        /* Same invoice set as Invoice Report (Invoice.aspx) / PSTCollectedPaidReport */
        SELECT
            @PSTId,
            inv.InvoiceID,
            inv.SiteId,
            inv.InvoiceDate,
            inv.InvoiceNo,
            inv.InvoicePSTAmount,
            inv.InvoicePSTAmount,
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
          AND ISNULL(inv.IsPSTPaid, 0) = 0
          AND ISNULL(inv.InvoicePSTAmount, 0) <> 0;

        /* Mark invoices as PST paid to govt */
        UPDATE i
        SET i.IsPSTPaid = 1
        FROM dbo.tbl_Invoice i
        INNER JOIN dbo.tbl_PSTCollectedPaidInvoice g ON g.InvoiceID = i.InvoiceID
        WHERE g.PSTCollectedPaidID = @PSTId;
    END
END
GO
