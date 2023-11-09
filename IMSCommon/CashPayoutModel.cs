using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class CashPayoutModel
    {
        /// <summary>
        /// Class Constructor
        /// </summary>
        public CashPayoutModel()
        {
            CashPayoutModelList = new List<CashPayoutDetailModel>();
            EODFileModelList = new List<EODFileModel>();
            CashPayoutEmployeeList = new List<CashPayoutDetailModel>();
            CashPayoutManagementEmployeeList = new List<CashPayoutDetailModel>();
            CashPayoutReceivedList = new List<CashPayoutDetailModel>();
        }
        // Public Properties
        public List<CashPayoutDetailModel> CashPayoutModelList { get; set; }
        public List<CashPayoutDetailModel> CashPayoutEmployeeList { get; set; }
        public List<CashPayoutDetailModel> CashPayoutManagementEmployeeList { get; set; }
        public List<CashPayoutDetailModel> CashPayoutReceivedList { get; set; }
        public List<EODFileModel> EODFileModelList { get; set; }

        public decimal EODCashpayoutId { get; set; }
        public decimal SNo { get; set; }
        public string TransactionDocId { get; set; }
        public DateTime TransactionDocDate { get; set; }
        public string StrTransactionDocDate { get; set; }
        public string SaleType { get; set; }
        public string PaymentBy { get; set; }
        public decimal CashRecieved { get; set; }
        public decimal AvailableCashToDepositInBank { get; set; }
        public decimal ActualBankDeposit { get; set; }
        public decimal CashPayOutFromTill { get; set; }
        public decimal CashLottoPayOutFromTill { get; set; }
        public decimal TotalPayout { get; set; }
        public decimal CashPaidToStorePurchase { get; set; }
        public decimal CashPaidToEmployee { get; set; }
        public decimal CashPaidToManagement { get; set; }
        public decimal CashShortAddedChange { get; set; }
        public decimal TotalInternalCashPaid { get; set; }
        public string CashPaidToEmmployeeName { get; set; }
        public string CashPaidToManagementName { get; set; }
        public decimal GiftCertificateUSDollar { get; set; }
        public decimal GrandTotalCashPaid { get; set; }
        public string InitiateBy { get; set; }
        public DateTime InitiateDate { get; set; }
        public string InitiateComment { get; set; }
        public string App1 { get; set; }
        public DateTime App1Date { get; set; }
        public string App1Comment { get; set; }
        public string App2 { get; set; }
        public DateTime App2Date { get; set; }
        public string App2Comment { get; set; }
        public string App3 { get; set; }
        public DateTime App3Date { get; set; }
        public string App3Comment { get; set; }
        public string App4 { get; set; }
        public DateTime App4Date { get; set; }
        public string App4Comment { get; set; }
        public string App5 { get; set; }
        public DateTime App5Date { get; set; }
        public string App5Comment { get; set; }
        public string PrintComment { get; set; }
        public int Status { get; set; }
        public DateTime PrintDate { get; set; }
        public string CompId { get; set; }
        public string SiteId { get; set; }
        public string CheckedBy { get; set; }
        public string VerifiedBy { get; set; }
        public string StrStatus { get; set; }
        public decimal CashPayoutFromDrawer { get; set; }
        public bool IsApproved { get; set; }
        public decimal ToSafeDrop { get; set; }
        public decimal CashInHand { get; set; }
        public decimal Difference { get; set; }
        public decimal CashOnHand { get; set; }
        public decimal CashReceivedRentOther { get; set; }
        public decimal CarWash { get; set; }
        public string SiteName { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfCashPaidToEmployee { get; set; }


        public int MonthNumber { get; set; }
        public decimal? SumOfCashRecieved { get; set; }
        public decimal? SumOfAvailableCashToDepositInBank { get; set; }
        public decimal? SumOfActualBankDeposit { get; set; }
        public decimal? SumOfCashPayOutFromTill { get; set; }
        public decimal? SumOfCashPayoutFromDrawer { get; set; }
        public decimal? SumOfCashLottoPayOutFromTill { get; set; }
        public decimal? SumOfTotalPayout { get; set; }
        public decimal? SumOfCashPaidToStorePurchase { get; set; }
        public decimal? SumOfCashPaidToManagement { get; set; }
        public decimal? SumOfCashShortAddedChange { get; set; }
        public decimal? SumOfTotalInternalCashPaid { get; set; }
        public decimal? SumOfGiftCertificateUSDollar { get; set; }
        public decimal? SumOfGrandTotalCashPaid { get; set; }
        public decimal? SumOfToSafeDrop { get; set; }
        public decimal? SumOfCashInHand { get; set; }
        public decimal? SumOfDifference { get; set; }
        public decimal? SumOfCashOnHand { get; set; }
        public decimal? SumOfCashReceivedRentOther { get; set; }
        public decimal? SumOfCarWash { get; set; }
        public int PaymentTypeId { get; set; }
        public decimal USDReceived { get; set; }
    }
}
