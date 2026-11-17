using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class ReportsModel
    {
    }
    public class CarWashModel
    {
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public string CarWashDate { get; set; }
        public decimal TotalCarWashSale { get; set; }
        public decimal GSTCollected { get; set; }
        public DateTime? TransactionDate { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfTotalCarWashSale { get; set; }
        public decimal SumOfTotalGSTCollected { get; set; }
    }


    public class CStoreReportModel
    {
        public int MonthNumber { get; set; }
        public int YearNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
        public string CStoreDate { get; set; }
        public DateTime SaleDocDate { get; set; }
        public decimal TotalCStoreSale { get; set; }
        public decimal GSTCollected { get; set; }
        public decimal PSTCollected { get; set; }
        public decimal SumOfTotalCStoreSale { get; set; }
        public decimal SumOfGSTCollected { get; set; }
        public decimal SumOfPSTCollected { get; set; }
    }


    public class FuelCommissionReportModel
    {
        public int MonthNumber { get; set; }
        public int YearNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
        public decimal SumOfTotalFuelVolume { get; set; }
        public decimal SumOfTotalFuelSale { get; set; }
        public decimal SumOfTotalFuelCommission { get; set; }
        public decimal SumOfGSTReceivedOnFC { get; set; }

        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal TotalFuelSale { get; set; }
        public decimal TotalFuelCommission { get; set; }
        public decimal GstReceivedOnFuelCommission { get; set; }
        public decimal TotalFuelVolume { get; set; }

    }

    public class RentReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumTotalDailyRent { get; set; }
        public decimal SumGrandTotalGSTPaid { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }

        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal TotalDailyRent { get; set; }
        public decimal GrandTotalGSTPaid { get; set; }
    }
    public class InvoiceRportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteCode { get; set; }
        public decimal InvoiceID { get; set; }
        public string StrReceiptDate { get; set; }
        public decimal SumOfAmountPaidByDrawer { get; set; }
        public decimal SumOfInvoiceGSTAmount { get; set; }
        public string SiteName { get; set; }
        public decimal AmountPaidByDrawer { get; set; }
        public decimal InvoiceGSTAmount { get; set; }
        public string VendorName { get; set; }
        public string InvoiceFileName { get; set; }
        public string SaleLink { get; set; }
        public decimal InvoiceTotalAmount { get; set; }
    }

    public class GSTReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }

        // Daily Report Properties
        public decimal TotalSaleExcludeGST { get; set; }
        public decimal TotalCarWashSale { get; set; }
        public decimal TotalFuelCommission { get; set; }
        public decimal TotalGSTReceivedOnSale { get; set; }
        public decimal TotalGSTReceivedOnFuelCommission { get; set; }
        public decimal TotalGSTPaidOnInvoice { get; set; }
        public decimal TotalGSTPaidOnRent { get; set; }


        // Monthly Report Properties
        public decimal SumOfTotalSaleExcludeGST { get; set; }
        public decimal SumOfTotalCarWashSale { get; set; }
        public decimal SumOfTotalFuelCommission { get; set; }
        public decimal SumOfTotalGSTReceivedOnSale { get; set; }
        public decimal SumOfTotalGSTReceivedOnFuelCommission { get; set; }
        public decimal SumOfTotalGSTPaidOnInvoice { get; set; }
        public decimal SumOfTotalGSTPaidOnRent { get; set; }


        public decimal TotalGSTPaid { get; set; }
        public decimal TotalGSTReceived { get; set; }
        public decimal TotalGSTBalance { get; set; }
        public string SiteName { get; set; }
        public string StrDate { get; set; }
        public string SiteCode { get; set; }
    }

    public enum ReportTypeEnum
    {
        Mothly = 1,
        Daily = 2,
        CStoreMonthlyReport = 3,
        FuelMonthlyReport = 4,
        CarWashMonthlyReport = 5,
        EmployeePaymentMonthlyReport = 6,
        CashSettlementMonthlyReport = 7,
        ElectronicSettlementReport = 8,
        CarWashDetailedMonthlyReport = 9,
        InvoiceMonthlyReport = 10,
        InvoiceDailyReport = 11,
        PSTMonthlyReport = 12,
        GSTMonthlyReport = 13,
        GSTDailyReport = 14,
        SkipSaleMonthlyReport = 16,
        SkipSaleDailyReport = 15,
        UberSaleMonthlyReport = 18,
        UberSaleDailyReport = 17,
        DoordashSaleMonthlyReport = 20,
        DoordashSaleDailyReport = 19,
        SalesComparisonReport = 21,
        DepartmentWiseSalesComparisonReport = 22,
        GSTPayableMonthlyReport = 23,
        GSTPayableQuaterlyReport = 24,
        DepartmentSalesMonthlyReport = 25,
        DepartmentSalesDailyReport = 26,
        FuelDailyReport = 27,
        CarWashDailyReport = 28,
        CStoreDailyReport = 29,
        PSTDailyReport = 30,
        CarWashDetailedDailyReport = 31,
        CashSettlementDailyReport = 32,
        ElectronicSettlementDailyReport = 33,
        FCMonthlyReport = 34,
        FCDailyReport = 35,
        EmpPayMonthlyReport = 37,
        EmpPayDailyReport = 38,
        CashReceivedDailyReport = 39,
        CashReceivedMonthlyReport = 40,
        SmokeMarginDailyReport=41,
        SmokeMarginMonthlyReport = 42,
        InventoryMonthlyReport=43,
        InventoryYearlyReport=44,
        InventoryDailyReport=45,
        USDDailyReport=46,
        USDMonthlyReport=47,
        LoanAccountDailyReport=48,
        LoanAccountMonthlyReport=49,
        BankDropDailyReport = 103,
        BankDropMonthlyReport = 104,
        BankRecReport = 105,
        PendingBankRecReport = 106,
        CreditCardRecReport = 107,
        PendingCreditCardRecReport = 108,
        BankCashReport = 115,
        CreditCardReport = 116,
        GSTCollectedPaidDailyReport = 117,
        GSTCollectedPaidMonthlyReport = 118,
        PSTCollectedPaidDailyReport = 119,
        PSTCollectedPaidMonthlyReport = 120,
    }

    public class GSTCollectedPaidReportModel
    {
        public string CompanyName { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
        public bool IsConsolidated { get; set; }
        public string StrFromDate { get; set; }
        public string StrToDate { get; set; }
        public string StrDate { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }

        public decimal SalesGstCollected { get; set; }
        public decimal PdiGstCollectedReceived { get; set; }
        public decimal OtherGstReceived { get; set; }
        public decimal TotalGstReceived { get; set; }

        public decimal InvoiceGstPaid { get; set; }
        public decimal PdiGstPaid { get; set; }
        public decimal OtherGstPaid { get; set; }
        public decimal TotalGstPaid { get; set; }

        public decimal TotalGstPayable { get; set; }

        public decimal InvoiceGstAdjust { get; set; }
        public decimal PdiGstAdjust { get; set; }
        public decimal OtherGstAdjust { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalInvoiceAmount { get; set; }
    }

    public class PSTCollectedPaidReportModel
    {
        public string CompanyName { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
        public bool IsConsolidated { get; set; }
        public string StrFromDate { get; set; }
        public string StrToDate { get; set; }
        public string StrDate { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }

        public decimal SalesPstCollected { get; set; }
        public decimal PdiPstCollectedReceived { get; set; }
        public decimal OtherPstReceived { get; set; }
        public decimal TotalPstReceived { get; set; }

        public decimal InvoicePstPaid { get; set; }
        public decimal PdiPstPaid { get; set; }
        public decimal OtherPstPaid { get; set; }
        public decimal TotalPstPaid { get; set; }

        public decimal TotalPstPayable { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalInvoiceAmount { get; set; }
    }

    public class SkipSaleReportModel
    {
        public DateTime TransactionDate { get; set; }
        public string SiteCode { get; set; }
        public int YearNumber { get; set; }
        public string SiteName { get; set; }
        public string StrDate { get; set; }
        public decimal SkipSalefromReconcillation { get; set; }
        public decimal SkipSaleFromPortal { get; set; }
        public decimal SkipSaleDiff { get; set; }
        public decimal SkipSettlement { get; set; }
        public decimal DiffSettlement { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfSkipSalefromReconcillation { get; set; }
        public decimal SumOfSkipSaleFromPortal { get; set; }
        public decimal SumOfSkipSaleDiff { get; set; }
        public decimal SumOfSkipSettlement { get; set; }
        public decimal SumOfDiffSettlement { get; set; }
    }
    public class UberSaleReportModel
    {
        public int YearNumber { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
        public string StrDate { get; set; }
        public decimal SumOfUberSalefromReconcillation { get; set; }
        public decimal SumOfUberSaleFromPortal { get; set; }
        public decimal SumOfUberSaleDiff { get; set; }
        public decimal SumOfUberSettlement { get; set; }
        public decimal SumOfDiffSettlement { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal UberSalefromReconcillation { get; set; }
        public decimal UberSaleFromPortal { get; set; }
        public decimal UberSaleDiff { get; set; }
        public decimal UberSettlement { get; set; }
        public decimal DiffSettlement { get; set; }
    }
    public class DoordashSaleReportModel
    {
        public int YearNumber { get; set; }
        public string SiteName { get; set; }
        public string SiteCode { get; set; }
        public string StrDate { get; set; }
        public decimal SumOfDoordashSalefromReconcillation { get; set; }
        public decimal SumOfDoordashSaleFromPortal { get; set; }
        public decimal SumOfDoordashSaleDiff { get; set; }
        public decimal SumOfDoordashSettlement { get; set; }
        public decimal SumOfDiffSettlement { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal DoordashSalefromReconcillation { get; set; }
        public decimal DoordashSaleFromPortal { get; set; }
        public decimal DoordashSaleDiff { get; set; }
        public decimal DoordashSettlement { get; set; }
        public decimal DiffSettlement { get; set; }
    }
    public class SalesComparisonReportModel
    {
        public int CurrentYear { get; set; }
        public string SiteName { get; set; }

        public decimal CurrentYearTotal_CStoreSale { get; set; }
        public decimal PreviousYearTotal_CStoreSale { get; set; }
        public decimal YearlyDifference_CStoreSale { get; set; }
        public string YearlyCStoreSaleDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_FuelSale { get; set; }
        public decimal PreviousYearTotal_FuelSale { get; set; }
        public decimal YearlyDifference_FuelSale { get; set; }
        public string YearlyFuelSaleDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_FuelCommission { get; set; }
        public decimal PreviousYearTotal_FuelCommission { get; set; }
        public decimal YearlyDifference_FuelCommission { get; set; }
        public string YearlyFuelCommissionDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_TotalFuelVolumeLiters { get; set; }
        public decimal PreviousYearTotal_TotalFuelVolumeLiters { get; set; }
        public decimal YearlyDifference_TotalFuelVolumeLiters { get; set; }
        public string YearlyTotalFuelVolumeLitersDifferenceInPercent { get; set; }
    }

    public class CompanyReportModel
    {
        public string CompanyName { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public string SiteAddress { get; set; }
        public string ContactNo { get; set; }
        public string EmailId { get; set; }
        public string EmailPassword { get; set; }

        public string Supervisor1 { get; set; } = string.Empty;
        public string ContacntNo1 { get; set; } = string.Empty;
        public string Supervisor2 { get; set; } = string.Empty;
        public string ContacntNo2 { get; set; } = string.Empty;

    }

    public class DepartmentWiseSalesComparisonReportModel
    {
        public int CurrentYear { get; set; }
        public string SiteName { get; set; }

        public decimal CurrentYearTotal_TobaccoSale { get; set; }
        public decimal PreviousYearTotal_TobaccoSale { get; set; }
        public decimal YearlyDifference_TobaccoSale { get; set; }
        public string YearlyTobaccoSaleDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_OnlineLottoSale { get; set; }
        public decimal PreviousYearTotal_OnlineLottoSale { get; set; }
        public decimal YearlyDifference_OnlineLottoSale { get; set; }
        public string YearlyOnlineLottoSaleDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_ScratchandWin { get; set; }
        public decimal PreviousYearTotal_ScratchandWin { get; set; }
        public decimal YearlyDifference_ScratchandWin { get; set; }
        public string YearlyScratchandWinDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_CigaretteSales { get; set; }
        public decimal PreviousYearTotal_CigaretteSales { get; set; }
        public decimal YearlyDifference_CigaretteSales { get; set; }
        public string YearlyCigaretteSalesDifferenceInPercent { get; set; }

        public decimal CurrentYearTotal_OtherSale { get; set; }
        public decimal PreviousYearTotal_OtherSale { get; set; }
        public decimal YearlyDifference_OtherSale { get; set; }
        public string YearlyOtherSaleDifferenceInPercent { get; set; }
    }
    public class GSTPayableReportModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal TotalGSTPaid { get; set; }
        public decimal TotalGSTReceived { get; set; }
        public decimal TotalGSTPayable { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public string SiteName { get; set; }
        public string Quarter { get; set; }
        public string CompanyName { get; set; }
    }

    public class TimesheetReportModel
    {
        public string ShiftName { get; set; }
        public string CompanyName { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public string StrDate { get; set; }
        public string Day { get; set; }
        public string Timings { get; set; }
        public decimal Hours { get; set; }
        public int NumOfDaysInMonth { get; set; }
        public Int64 RowRank { get; set; }

        public string Remark { get; set; }
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }
        public decimal BusinessHours { get; set; }


        public List<TimesheetEmployeeModel> EmployeeList { get; set; } = new List<TimesheetEmployeeModel>();
        public List<TimesheetDetailReportModel> TimesheetDetail { get; set; } = new List<TimesheetDetailReportModel>();
    }

    public class TimesheetEmployeeModel
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public Int64 RowRank { get; set; }
    }

    public class TimesheetDetailReportModel
    {
        public string ShiftName { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public string Day { get; set; }
        public string StrDate { get; set; }
        public string Timings { get; set; }
        public decimal Hours { get; set; }
        public string StrHours { get; set; }
        public long RowRank { get; set; }
        public int RowDateRank { get; set; }
        public decimal WorkingHours { get; set; }


        public string Remark { get; set; }
        public string SiteCode { get; set; }
        public string CompanyName { get; set; }
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }
        public decimal BusinessHours { get; set; }
        public decimal HoursDifference { get; set; }

    }

    public class DepartmentSalesReportModel
    {
        public int YearNumber { get; set; }
        public string SaleDocDate { get; set; }
        public string SiteName { get; set; }
        public decimal CStoreSale { get; set; }
        public decimal TobaccoSale { get; set; }
        public decimal OnlineLottoSale { get; set; }
        public decimal ScratchandWin { get; set; }
        public decimal MilkSale { get; set; }
        public decimal WWFSale { get; set; }
        public decimal PhoneCardSale { get; set; }
        public decimal GiftCardSale { get; set; }
        public decimal ActivationFee { get; set; }
        public decimal OtherSale { get; set; }
        public decimal CigaretteSales { get; set; }
        public decimal TotalOfCategoriesSale { get; set; }
        public decimal DifferenceOfCategory { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfCStoreSale { get; set; }
        public decimal SumOfTobaccoSale { get; set; }
        public decimal SumOfOnlineLottoSale { get; set; }
        public decimal SumOfScratchandWin { get; set; }
        public decimal SumOfMilkSale { get; set; }
        public decimal SumOfWWFSale { get; set; }
        public decimal SumOfPhoneCardSale { get; set; }
        public decimal SumOfGiftCardSale { get; set; }
        public decimal SumOfActivationFee { get; set; }
        public decimal SumOfOtherSale { get; set; }
        public decimal SumOfCigaretteSales { get; set; }
        public decimal SumOfTotalOfCategoriesSale { get; set; }
        public decimal SumOfDifferenceOfCategory { get; set; }
        public decimal SumOfTax { get; set; }
        public decimal Tax { get; set; }
        public string SiteCode { get; set; }
    }
    public class PayrollCompanyModel
    {
        public string PayrollCompanyId { get; set; }
        public string PayrollCompanyName { get; set; }
    }
    public class SiteCompanyModel
    {
        public string PayrollCompanyId { get; set; }
        public string PayrollCompanyName { get; set; }
    }
    public class SiteCommonModel
    {
        public string SiteId { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
    }
    public class EmployeeModelDropdown
    {
        public string EmpId { get; set; }
        public string EmpName { get; set; }
    }
    public class PayrollReportModel
    {
        public string Sitename { get; set; }
        public string EmpName { get; set; }
        public int StatementYear { get; set; }
        public string Months { get; set; }
        public decimal MonthHours { get; set; }
        public decimal WageRate { get; set; }
        public decimal Incentives { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PayrollAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal AmountToBePaid { get; set; }
        public decimal PersonalLoan { get; set; }
        public decimal Advance { get; set; }
        public decimal Difference { get; set; }
        public decimal FinalAdjustment { get; set; }
        public decimal PayrollHours { get; set; }
        public decimal OTHours { get; set; }
        public decimal Stathrs_1_5 { get; set; }
        public decimal Stathrs { get; set; }
        public decimal CashRate { get; set; }
        public decimal CashPayment { get; set; }
        public decimal BalanceToBePay { get; set; }
        public string PayrollCompanyName { get; set; }
        public string EmpId { get; set; }
    }
    public class PhoneCardGiftCardSaleReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string ItemCategoryName { get; set; }
        public string StrSessionDate { get; set; }
        public decimal ActivationFee { get; set; }
        public decimal GST { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total { get; set; }
    }

    public class EmployeePaymentReportModel
    {
        public string SiteCode { get; set; }
        public string StrTransactionDocDate { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public int YearNumber { get; set; }
        public string SiteName { get; set; }
        public string PaymentBy { get; set; }
        public string PaymentType { get; set; }
        public string CashPaidToEmmployeeName { get; set; }
        public decimal SumOfCashPaidToEmployee { get; set; }
        public decimal CashPaidToEmployee { get; set; }
        public decimal EODCashpayoutId { get; set; }
        public string InitiateBy { get; set; }
    }
    public class SiteHoursReportModel
    {
        public string SiteName { get; set; }
        public string EmployeeName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string ShiftName { get; set; }
        public int Hours { get; set; }
        public string Remark { get; set; }
        public int BusinessHours { get; set; }
    }
    public class CashReceivingReportModel
    {
        public string SiteName { get; set; }
        public string StrDate { get; set; }
        public string EmployeeName { get; set; }
        public decimal EmployeeAmount { get; set; }
        public string PaymentType { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public int YearNumber { get; set; }
        public decimal SumOfEmployeeAmount { get; set; }
        public string SiteId { get; set; }
        public decimal EODCashpayoutId { get; set; }
        public string InitiateBy { get; set; }
    }

   public class SmokeMarginReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string ItemCategoryName { get; set; }
        public string Item { get; set; }
        public int PackSize { get; set; }
        public decimal BuyingPrice { get; set; }
        public decimal MarkUp { get; set; }
        public decimal SPOnePk { get; set; }
        public decimal MarginOnePk { get; set; }
        public decimal MarginOnePkDeal { get; set; }
        public decimal SPOnePkDeal { get; set; }
        public decimal SPTwoPk { get; set; }
        public decimal MarginTwoPk { get; set; }
        public decimal MarginTwoPkDeal { get; set; }
        public decimal SPTwoPkDeal { get; set; }
        public decimal RegularCarton { get; set; }
        public decimal MarginRegularCarton { get; set; }
        public decimal DiscountedCarton { get; set; }
        public decimal MarginDiscountedCarton { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
    }

    public class InventoryReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string ItemCategoryName { get; set; }
        public string Item { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public string StockPointName { get; set; }
        public decimal Quantity { get; set; }
        public decimal DifferenceQuantity { get; set; }
        public decimal ReturnQuantity { get; set; }
        public string SiteId { get; set; }
    }
    public class USDReceiveReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal usdReceive { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
    }
    public class LoanAccountReportModel
    {
        public string ConsultantName { get; set; }
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public string StrPaymentDate { get; set; }
        public decimal Charges { get; set; }
        public decimal FinalCharges { get; set; }
        public decimal ClientDiscount { get; set; }
        public decimal PaymentAmount { get; set; }
        public string ClientName { get; set; }
        public string Education { get; set; }
        public string IELTS { get; set; }
        public string VisaType   { get; set; }
        public string VisaScheme { get; set; }
        public string PaidTo { get; set; }
        public string MOP { get; set; }
        public string PaymentRemark { get; set; }
    }
    public class BankReceiveReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public string Bank { get; set; }
        public decimal ActualBankDropAmount { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }
        public string BankDropID { get; set; }
        public decimal? SumOfAvailableCashToDepositInBank { get; set; }
        public decimal? SumOfActualBankDeposit { get; set; }
        public decimal? SumOfToSafeDrop { get; set; }
        public decimal? SumOfCashInHand { get; set; }
        public decimal? SumOfDifference { get; set; }
    }
    public class BankRecReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal usdReceive { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string VendorDesc { get; set; }
        public decimal BDebit { get; set; }
        public decimal BCredit { get; set; }
        public string BCheque { get; set; }
        public string SiteId { get; set; }
        public string Bank { get; set; }
        public DateTime FromDt { get; set; }
        public DateTime ToDt { get; set; }
        public DateTime CreateDt { get; set; }
        public string BankTranSNo { get; set; }
        public string BankDropId { get; set; }
        public string BStatus { get; set; }
        public decimal TotalAmt { get; set; }
        public string TransactionType { get; set; }
        public string CreditCardSNo { get; set; }
        public string BankVoucherNo { get; set; }
        public string FrBank { get; set; }
        public string ToBank { get; set; }
        public string ToSiteId { get; set; }
        public string FrSiteId { get; set; }
        public string CCSiteId { get; set; }
        public string SattlementNo { get; set; }
        public string DirConcile { get; set; }
        public string InvoiceId { get; set; }
        public decimal gstCollect { get; set; }
        public decimal gstPaid { get; set; }
        public decimal Diff { get; set; }
        public decimal PrincipalBalanceAmount { get; set; }
        public decimal SetDiff { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal RNetAmount { get; set; }

    }
    public class AccountModel
    {
        public int ID { get; set; }
        public string SiteId { get; set; }
        public string AccountNo { get; set; }
        public DateTime AccountOpeningDate { get; set; }
        public decimal AccountOpeningBalance { get; set; }
        public string CrCardNm { get; set; }
        public string CrCardNo { get; set; }
        public string Particular { get; set; }
    }
    public class PnlReport
    {
        public int ID { get; set; }
        public string SiteId { get; set; }
        public string SiteName { get; set; }
        public string MonthName { get; set; }
        public decimal SalePos { get; set; }
        public decimal BankDeposit { get; set; }
        public decimal DepositEFT { get; set; }
        public decimal Purchase { get; set; }
        public decimal PnL { get; set; }
        public decimal VendorPayment { get; set; }
        public decimal CreditCardPayment { get; set; }
        public decimal SettlementCredit { get; set; }
        public decimal SettlementDebit { get; set; }
        public decimal DirectReconsileDebit { get; set; }
        public decimal DirectReconsileCredit { get; set; }
        public decimal FromBank { get; set; }
        public decimal ToBank { get; set; }

    }
    public class SitePnLSectionModel
    {
        public bool IsConsolidated { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public List<PnlReport> Rows { get; set; }

        public SitePnLSectionModel()
        {
            Rows = new List<PnlReport>();
        }
    }
    public class CreditCardRecReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal usdReceive { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string VendorDesc { get; set; }
        public decimal BDebit { get; set; }
        public decimal BCredit { get; set; }
        public string BCheque { get; set; }
        public string SiteId { get; set; }
        public string Bank { get; set; }
        public DateTime FromDt { get; set; }
        public DateTime ToDt { get; set; }
        public DateTime CreateDt { get; set; }
        public string BankTranSNo { get; set; }
        public string BankDropId { get; set; }
        public string BStatus { get; set; }
        public decimal TotalAmt { get; set; }
        public string TransactionType { get; set; }
        public string CreditCardSNo { get; set; }
        public string BankVoucherNo { get; set; }
        public string FrBank { get; set; }
        public string ToBank { get; set; }
        public string ToSiteId { get; set; }
        public string FrSiteId { get; set; }
        public string CCSiteId { get; set; }
        public string SattlementNo { get; set; }
        public string DirConcile { get; set; }
        public string InvoiceId { get; set; }
    }
    public class CreditCardReportModel
    {
        public int YearNumber { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public string SiteName { get; set; }
        public string StrTransactionDate { get; set; }
        public decimal usdReceive { get; set; }
        public decimal usdDeposit { get; set; }
        public decimal Balance { get; set; }
        public string SiteCode { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string VendorDesc { get; set; }
        public decimal BDebit { get; set; }
        public decimal BCredit { get; set; }
        public string BCheque { get; set; }
        public string SiteId { get; set; }
        public string Bank { get; set; }
        public DateTime FromDt { get; set; }
        public DateTime ToDt { get; set; }
        public DateTime CreateDt { get; set; }
        public string BankTranSNo { get; set; }
        public string BankDropId { get; set; }
        public string BStatus { get; set; }
        public decimal TotalAmt { get; set; }
        public string TransactionType { get; set; }
        public string CreditCardSNo { get; set; }
        public string BankVoucherNo { get; set; }
        public string FrBank { get; set; }
        public string ToBank { get; set; }
        public string ToSiteId { get; set; }
        public string FrSiteId { get; set; }
        public string CCSiteId { get; set; }
        public string SattlementNo { get; set; }
        public string DirConcile { get; set; }
        public string InvoiceId { get; set; }
        public decimal gstCollect { get; set; }
        public decimal gstPaid { get; set; }
        public decimal Diff { get; set; }
        public decimal PrincipalBalanceAmount { get; set; }
        public int CreditCardExp { get; set; }
        public int CCBankPayment { get; set; }
        public decimal CreditBalance { get; set; }
    }
}