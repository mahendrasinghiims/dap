ALTER PROC [dbo].[GetPnLReportData]
(
    @SiteCode VARCHAR(100) = NULL,
    @Year INT = 0,
    @Month INT = 0,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL OR @ToDate IS NULL
    BEGIN
        IF ISNULL(@Year, 0) <= 0
            SET @Year = YEAR(GETDATE());

        IF ISNULL(@Month, 0) BETWEEN 1 AND 12
        BEGIN
            SET @FromDate = DATEFROMPARTS(@Year, @Month, 1);
            SET @ToDate = EOMONTH(@FromDate);
        END
        ELSE
        BEGIN
            SET @FromDate = DATEFROMPARTS(@Year, 1, 1);
            SET @ToDate = DATEFROMPARTS(@Year, 12, 31);
        END
    END

    IF @FromDate > @ToDate
    BEGIN
        DECLARE @SwapDate DATE = @FromDate;
        SET @FromDate = @ToDate;
        SET @ToDate = @SwapDate;
    END

    DECLARE @ToExclusive DATETIME = DATEADD(DAY, 1, CAST(@ToDate AS DATETIME));

    ;WITH MonthlyData AS
    (
        SELECT
            FORMAT(TransactionDate, 'MMM-yy') AS MonthName,
            YEAR(TransactionDate) AS YearNumber,
            DATEPART(MONTH, TransactionDate) AS MonthNumber,
            SUM([dbo].[udf_GetBankDropAmount](BankDropId, SiteId)) AS BankDeposit,
            SUM([dbo].[udf_GetInvoiceAmount](InvoiceId, SiteId)) AS VendorPayment
        FROM BankTranSave
        WHERE TransactionDate >= @FromDate
          AND TransactionDate < @ToExclusive
          AND (@SiteCode IS NULL OR SiteId = @SiteCode)
        GROUP BY
            FORMAT(TransactionDate, 'MMM-yy'),
            YEAR(TransactionDate),
            DATEPART(MONTH, TransactionDate)
    )
    SELECT
        m.MonthName,
        CAST(ISNULL(pos.SalePos, 0) AS NUMERIC(18, 2)) AS SalePos,
        CAST(ISNULL(m.BankDeposit, 0) AS NUMERIC(18, 2)) AS BankDeposit,
        CAST(ISNULL(m.VendorPayment, 0) AS NUMERIC(18, 2)) AS VendorPayment,
        CAST(ISNULL(b.SettlementCredit, 0) AS NUMERIC(18, 2)) AS SettlementCredit,
        CAST(ISNULL(b.SettlementDebit, 0) AS NUMERIC(18, 2)) AS SettlementDebit,
        CAST(ISNULL(b.DirectReconsileDebit, 0) AS NUMERIC(18, 2)) AS DirectReconsileDebit,
        CAST(ISNULL(b.DirectReconsileCredit, 0) AS NUMERIC(18, 2)) AS DirectReconsileCredit,
        CAST(ISNULL(b.CreditCardPayment, 0) AS NUMERIC(18, 2)) AS CreditCardPayment,
        CAST(ISNULL(b.FromBank, 0) AS NUMERIC(18, 2)) AS FromBank,
        CAST(ISNULL(b.ToBank, 0) AS NUMERIC(18, 2)) AS ToBank,
        CAST(
            (
                ISNULL(m.BankDeposit, 0) + ISNULL(b.FromBank, 0) + ISNULL(b.SettlementCredit, 0) + ISNULL(b.DirectReconsileCredit, 0)
            )
            -
            (
                ISNULL(m.VendorPayment, 0) + ISNULL(b.CreditCardPayment, 0) + ISNULL(b.SettlementDebit, 0) + ISNULL(b.DirectReconsileDebit, 0) + ISNULL(b.ToBank, 0)
            )
        AS NUMERIC(18, 2)) AS PnL
    FROM MonthlyData m
    OUTER APPLY
    (
        SELECT SUM(CStoreSale) AS SalePos
        FROM TenderDetail
        WHERE SiteCode = @SiteCode
          AND SaleDocDate >= @FromDate
          AND SaleDocDate < @ToExclusive
          AND YEAR(SaleDocDate) = m.YearNumber
          AND MONTH(SaleDocDate) = m.MonthNumber
    ) pos
    OUTER APPLY
    (
        SELECT
            SUM(CASE WHEN SattlementNo IS NOT NULL THEN BCredit ELSE 0 END) AS SettlementCredit,
            SUM(CASE WHEN SattlementNo IS NOT NULL THEN BDebit ELSE 0 END) AS SettlementDebit,
            SUM(CASE WHEN DirConcile = 'Direct Reconciled' THEN BDebit ELSE 0 END) AS DirectReconsileDebit,
            SUM(CASE WHEN DirConcile = 'Direct Reconciled' THEN BCredit ELSE 0 END) AS DirectReconsileCredit,
            SUM(CASE WHEN CreditCardSNo IS NOT NULL THEN BDebit ELSE 0 END) AS CreditCardPayment,
            SUM(CASE WHEN FrBank IS NOT NULL THEN BCredit ELSE 0 END) AS FromBank,
            SUM(CASE WHEN ToBank IS NOT NULL THEN BDebit ELSE 0 END) AS ToBank
        FROM BankTranSave
        WHERE SiteId = @SiteCode
          AND TransactionDate >= @FromDate
          AND TransactionDate < @ToExclusive
          AND YEAR(TransactionDate) = m.YearNumber
          AND MONTH(TransactionDate) = m.MonthNumber
    ) b
    ORDER BY m.YearNumber, m.MonthNumber;
END
