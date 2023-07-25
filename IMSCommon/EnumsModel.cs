
namespace IMSCommon
{
    #region [Voucher Type Enum]
    /// <summary>
    /// Voucher Type Enum
    /// </summary>
    public enum VoucherTypeEnum
    {
        GeneralVoucher = 1,
        ContraVoucher = 2,
        SaleVoucher = 3,
        PurchaseVoucher = 4,
        SaleReturnVoucher = 5,
        PurchaseReturnVoucher = 6,
        ReceiptVoucher = 7,
        PaymentVoucher = 8,
        StockTransferVoucher = 9,
        OpeningVoucher = 10
    }
    #endregion

    #region [Category Type Enum]
    /// <summary>
    /// Category Type Enum
    /// </summary>
    public enum ItemCategoryEnum
    {
        Fuel = 1,
        Lotto = 2,
        Milk = 3,
        Tobacco = 4,
        Tender = 5,
        Other = 6,
        ECigarette=7,
    }
    #endregion

    #region [Ledger Enum]
    /// <summary>
    /// Ledger Enum
    /// </summary>
    public enum LedgerEnum
    {
        CashInHand = 1,
        Sale = 2,
        Purchase = 3,
        PurchaseReturn = 4,
        DiscountReceive = 5,
        DiscountAllowed = 6,
        OtherCharges = 7,
        GST = 8,
        CreditDebitCard = 9,
    }
    #endregion

    #region [MOP Enum]
    /// <summary>
    /// MOP Enum
    /// </summary>
    public enum MOPEnum
    {
        Cash = 1,
        DirectDebit = 2,
        CreditCard = 3,
        Cheque = 4,
        Other = 5,
    }
    #endregion

    #region [Ledger Enum]
    /// <summary>
    /// Ledger Enum
    /// </summary>
    public enum AccountGroupEnum
    {
        Primary = 1,
        CapitalAccount = 2,
        ReservesSurplus = 3,
        CurrentAssets = 4,
        BankAccounts = 5,
        CashInhand = 6,
        DepositsAsset = 7,
        LoansAdvancesAsset = 8,
        StockInHand = 9,
        SundryDebtors = 10,
        CurrentLiabilities = 11,
        DutiesTaxes = 12,
        Provisions = 13,
        SundryCreditors = 14,
        DirectExpenses = 15,
        DirectIncomes = 16,
        FixedAssets = 17,
        IndirectExpenses = 18,
        IndirectIncomes = 19,
        Investments = 20,
        LoansLiability = 21,
        BankODAc = 22,
        SecuredLoans = 23,
        UnsecuredLoans = 24,
        MiscExpensesASSET = 25,
        PurchaseAccounts = 26,
        SalesAccounts = 27,
        SuspenseAc = 28,
    }
    #endregion

    #region [StockPoint Enum]
    /// <summary>
    /// StockPoint Enum
    /// </summary>
    public enum StockPointEnum
    {
        Store = 1,
        FrontOffice = 2,
    }
    #endregion

    #region [Other Category Items Enum]
    /// <summary>
    /// StockPoint Enum
    /// </summary>
    public enum OthersEnum
    {
        PhoneCard = 53,
        GiftCard = 54,
    }
    #endregion

    #region [Tax Enum]
    /// <summary>
    /// StockPoint Enum
    /// </summary>
    public enum TaxEnum
    {
        GST = 1,
        PST = 2,
    }
    #endregion
}
