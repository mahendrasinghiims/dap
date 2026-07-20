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
        CreatedDate DATETIME NULL DEFAULT(GETDATE()),
        UpdatedDate DATETIME NULL
    );
END
GO

-- Allow multi-site (comma-separated) codes on entry records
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
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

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
                UpdatedDate = GETDATE()
            WHERE ID = @ExistingId;

            SET @Message = '2';
            RETURN;
        END

        IF EXISTS (
            SELECT 1
            FROM dbo.tbl_GSTCollectedPaid
            WHERE SiteCode = @SiteCode
              AND ISNULL(IsSubmitted, 0) = 1
              AND CONVERT(DATE, @FromDate) <= CONVERT(DATE, ToDate)
              AND CONVERT(DATE, @ToDate) >= CONVERT(DATE, FromDate)
        )
        BEGIN
            SET @Message = '4';
            RETURN;
        END

        INSERT INTO dbo.tbl_GSTCollectedPaid
        (
            CompanyName, SiteCode, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
            SalesGstCollected, PdiGstCollectedReceived, OtherGstReceived, TotalGstReceived,
            InvoiceGstPaid, PdiGstPaid, OtherGstPaid, TotalGstPaid, TotalGstPayable,
            Adjustment, NetGstPayable, IsSubmitted, InitiateBy, Remarks, CreatedDate
        )
        VALUES
        (
            @CompanyName, @SiteCode, @FromDate, @ToDate, @MonthNo, @MonthName, @IsMonthly,
            @SalesGstCollected, @PdiGstCollectedReceived, @OtherGstReceived, @TotalGstReceived,
            @InvoiceGstPaid, @PdiGstPaid, @OtherGstPaid, @TotalGstPaid, @TotalGstPayable,
            @Adjustment, @NetGstPayable, @IsSubmitted, @InitiateBy, @Remarks, GETDATE()
        );

        SET @Message = '1';
        RETURN;
    END

    IF @ProcId = 2
    BEGIN
        SELECT TOP 1 ID
        FROM dbo.tbl_GSTCollectedPaid
        WHERE SiteCode = @SiteCode
          AND CONVERT(DATE, FromDate) = CONVERT(DATE, @FromDate)
          AND CONVERT(DATE, ToDate) = CONVERT(DATE, @ToDate)
        ORDER BY ID DESC;

        SET @Message = '';
        RETURN;
    END

    IF @ProcId = 3
    BEGIN
        SELECT
            ID, CompanyName, SiteCode, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
            SalesGstCollected, PdiGstCollectedReceived, OtherGstReceived, TotalGstReceived,
            InvoiceGstPaid, PdiGstPaid, OtherGstPaid, TotalGstPaid, TotalGstPayable,
            Adjustment, NetGstPayable, IsSubmitted, InitiateBy, Remarks
        FROM dbo.tbl_GSTCollectedPaid
        WHERE ID = @ID;

        SET @Message = '';
        RETURN;
    END

    IF @ProcId = 4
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
            UpdatedDate = GETDATE()
        WHERE ID = @ID;

        SET @Message = '2';
        RETURN;
    END

    IF @ProcId = 5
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
        RETURN;
    END

    SET @Message = 'Invalid ProcId';
END
GO

-- Optional cleanup for duplicate rows already inserted (keep lowest ID per site/period):
-- DELETE g
-- FROM dbo.tbl_GSTCollectedPaid g
-- INNER JOIN (
--     SELECT SiteCode, FromDate, ToDate, MIN(ID) AS KeepId
--     FROM dbo.tbl_GSTCollectedPaid
--     GROUP BY SiteCode, FromDate, ToDate
--     HAVING COUNT(*) > 1
-- ) d ON g.SiteCode = d.SiteCode
--    AND CONVERT(DATE, g.FromDate) = CONVERT(DATE, d.FromDate)
--    AND CONVERT(DATE, g.ToDate) = CONVERT(DATE, d.ToDate)
--    AND g.ID <> d.KeepId;
GO
