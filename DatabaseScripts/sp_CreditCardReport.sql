-- CreditCardSave.InvId and CrCardNm can hold one id or a comma-separated list.
-- Comparing that text to tbl_Invoice.InvoiceID (decimal) raises:
--   Error converting data type varchar to numeric.
CREATE OR ALTER PROCEDURE [dbo].[sp_CreditCardReport]
    @ReportType INT,
    @CrCardNm VARCHAR(50) = '',
    @EmployeeId VARCHAR(20) = '',
    @FromDate DATETIME = NULL,
    @ToDate DATETIME = NULL,
    @id INT = 0,
    @OpeningBalance VARCHAR(100) = '0'
AS
BEGIN
    SET NOCOUNT ON;

    CREATE TABLE #tempData (
        ID INT IDENTITY(1,1),
        TransactionDate DATETIME,
        StrTransactionDate VARCHAR(100),
        [Description] VARCHAR(2000),
        VendorDesc VARCHAR(2000),
        BDebit DECIMAL(18,2),
        BCredit DECIMAL(18,2),
        DirConcile VARCHAR(100),
        SiteName VARCHAR(100),
        SiteId VARCHAR(100),
        InvoiceId VARCHAR(100),
        sno INT,
        CreditCardExp INT,
        CCBankPayment INT,
        CreditBalance DECIMAL(18,2)
    );

    INSERT INTO #tempData (
        TransactionDate, StrTransactionDate, [Description], VendorDesc, BDebit, BCredit,
        DirConcile, SiteName, SiteId, InvoiceId, sno, CreditCardExp, CCBankPayment, CreditBalance)
    SELECT
        bt.[TransactionDate],
        REPLACE(CONVERT(VARCHAR(20), bt.[TransactionDate], 106), ' ', '-') AS [StrTransactionDate],
        CASE WHEN bts.BankRefNo IS NULL THEN bt.BankRefNo ELSE bts.Description END AS [Description],
        bt.[VendorDesc],
        bt.[BDebit],
        bt.[BCredit],
        bts.DirConcile,
        'NA' AS SiteName,
        ISNULL(INV.SiteId, bt.SiteId) AS SiteId,
        ISNULL(NULLIF(LTRIM(RTRIM(bts.InvId)), ''), '0') AS InvoiceId,
        bt.sno,
        ISNULL(TRY_CONVERT(INT,
            CASE
                WHEN CHARINDEX(',', bts.CrCardNm) > 0 THEN LTRIM(RTRIM(LEFT(bts.CrCardNm, CHARINDEX(',', bts.CrCardNm) - 1)))
                ELSE NULLIF(LTRIM(RTRIM(bts.CrCardNm)), '')
            END), 0) AS CrCardNm,
        ISNULL(TRY_CONVERT(INT, NULLIF(LTRIM(RTRIM(bts.CrCardPayId)), '')), 0) AS CrCardPayId,
        ISNULL(bt.CreditBalance, 0) AS CreditBalance
    FROM CreditCard bt
    LEFT JOIN CreditCardSave bts ON bt.SNo = bts.CrSNo
    OUTER APPLY (
        SELECT TRY_CONVERT(DECIMAL(12, 0),
            CASE
                WHEN CHARINDEX(',', bts.InvId) > 0 THEN LTRIM(RTRIM(LEFT(bts.InvId, CHARINDEX(',', bts.InvId) - 1)))
                ELSE NULLIF(LTRIM(RTRIM(bts.InvId)), '')
            END) AS FirstInvoiceId
    ) invKey
    LEFT JOIN tbl_Invoice INV ON INV.InvoiceID = invKey.FirstInvoiceId
    WHERE bt.[TransactionDate] BETWEEN @FromDate AND @ToDate
      AND (@CrCardNm = '0' OR bt.TransactionType = @CrCardNm)
    ORDER BY bt.sno DESC;

    SELECT
        TransactionDate, StrTransactionDate, [Description], VendorDesc, BDebit, BCredit,
        DirConcile, SiteName, SiteId, InvoiceId, sno, CreditCardExp, CCBankPayment, CreditBalance
    FROM #tempData;

    DROP TABLE #tempData;
END;
