
#region [ Namespaces ]

using IMSCommon;
using IMSCommon.Interfaces;
using IMSEntityModel;
using PayrollDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using static System.Data.Entity.Infrastructure.Design.Executor;

#endregion

namespace IMSDataProvider
{
    public class ReportsProvider : BaseDataProvider, IReport
    {


        #region [Get Cash Bank Book Report]
        /// <summary>
        /// Data Provider - Get Cash Bank Book Report
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="ledgerId"></param>
        /// <returns></returns>
        public List<CashBookReportModel> GetCashBankBookReport(DateTime startDate, DateTime endDate, int ledgerId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    startDate = startDate.Date; endDate = endDate.Date;
                    List<CashBookReportModel> lstResultCashBookReportModel = new List<CashBookReportModel>();
                    CashBookReportModel reportRow = new CashBookReportModel();

                    var previousTransactions = db.Tbl_LedgerTransaction.Where(cc => cc.LedgerID == ledgerId && cc.SiteCode == SiteCode
                                                               && EntityFunctions.TruncateTime(cc.ReferenceDate) < startDate)
                                                                            .Select(cc => new
                                                                            {
                                                                                LedgerId = cc.LedgerID,
                                                                                DrAmount = cc.DrAmount,
                                                                                CrAmount = cc.CrAmount,
                                                                                TransactionDate = cc.ReferenceDate
                                                                            }).ToList();

                    // Calculating Opening Balance Of The Report
                    decimal openingBalanceAmount = previousTransactions.Sum(cc => cc.DrAmount) - previousTransactions.Sum(cc => cc.CrAmount);
                    openingBalanceAmount = Math.Round(openingBalanceAmount, 2, MidpointRounding.ToEven);
                    reportRow.TransactionDate = startDate;
                    reportRow.StrTransactionDate = startDate.ToString("dd/MMM/yyyy");
                    if (openingBalanceAmount >= 0)
                    {
                        reportRow.DebitAmount = openingBalanceAmount;
                        reportRow.StrDebitAmount = openingBalanceAmount.ToString();
                    }
                    else
                    {
                        reportRow.CreditAmount = openingBalanceAmount;
                        reportRow.StrCreditAmount = openingBalanceAmount.ToString();
                    }

                    reportRow.BalanceAmount = openingBalanceAmount;
                    reportRow.StrBalanceAmount = openingBalanceAmount.ToString();
                    reportRow.Particulars = "Opening Balance";
                    lstResultCashBookReportModel.Add(reportRow);

                    // Getting Transactions Between The Dates
                    var ledgerTransactions = db.Tbl_LedgerTransaction.Where(cc => cc.LedgerID == ledgerId
                                                                                                   && EntityFunctions.TruncateTime(cc.ReferenceDate) >= startDate
                                                                                                   && EntityFunctions.TruncateTime(cc.ReferenceDate) <= endDate).ToList();
                    decimal balanceAmount = openingBalanceAmount;
                    foreach (var ledgerTransaction in ledgerTransactions)
                    {
                        var voucherTransactions = db.Tbl_LedgerTransaction.Where(cc => cc.ReferenceNo == ledgerTransaction.ReferenceNo
                                                                                                          && cc.LedgerID != ledgerId).ToList();

                        // Getting Transactions All Transactions Against Voucher

                        foreach (var voucher in voucherTransactions)
                        {

                            balanceAmount = voucher.DrAmount > 0 ?
                                                                     balanceAmount - voucher.DrAmount :
                                                                     balanceAmount + voucher.CrAmount;
                            reportRow = new CashBookReportModel();
                            reportRow.BalanceAmount = balanceAmount;
                            reportRow.StrBalanceAmount = balanceAmount.ToString();
                            reportRow.TransactionDate = voucher.ReferenceDate;
                            reportRow.VoucherNo = voucher.ReferenceNo;
                            reportRow.StrTransactionDate = voucher.ReferenceDate.ToString("dd/MMM/yyyy");
                            reportRow.DebitAmount = voucher.CrAmount;
                            reportRow.StrDebitAmount = voucher.CrAmount > 0 ? voucher.CrAmount.ToString() : string.Empty;
                            reportRow.CreditAmount = voucher.DrAmount;
                            reportRow.StrCreditAmount = voucher.DrAmount > 0 ? voucher.DrAmount.ToString() : string.Empty;
                            reportRow.VoucherType = voucher.Tbl_VoucherType.VoucherTypeName;
                            reportRow.Particulars = voucher.Tbl_Ledger.Tbl_AccountGroup.AccountGroupName;
                            lstResultCashBookReportModel.Add(reportRow);
                        }
                    }
                    reportRow = new CashBookReportModel();


                    reportRow.TransactionDate = endDate;
                    reportRow.StrTransactionDate = endDate.ToString("dd/MMM/yyyy");
                    if (balanceAmount >= 0)
                    {
                        reportRow.DebitAmount = balanceAmount;
                        reportRow.StrDebitAmount = balanceAmount.ToString();
                    }

                    else
                    {
                        reportRow.CreditAmount = balanceAmount;
                        reportRow.StrCreditAmount = balanceAmount.ToString();
                    }

                    reportRow.Particulars = "Closing Balance";
                    lstResultCashBookReportModel.Add(reportRow);
                    return lstResultCashBookReportModel;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<CashBookReportModel>();
            }
        }
        #endregion

        #region [Get Cash Bank Book Report]
        /// <summary>
        /// Data Provider - Get Cash Bank Book Report
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="ledgerId"></param>
        /// <returns></returns>
        public List<CashBookReportModel> GetLedgerWiseReport(DateTime startDate, DateTime endDate, int ledgerId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    startDate = startDate.Date; endDate = endDate.Date;
                    List<CashBookReportModel> lstResultCashBookReportModel = new List<CashBookReportModel>();
                    CashBookReportModel reportRow = new CashBookReportModel();

                    var previousTransactions = db.Tbl_LedgerTransaction.Where(cc => cc.LedgerID == ledgerId && SiteCode == cc.SiteCode
                                                               && EntityFunctions.TruncateTime(cc.ReferenceDate) < startDate)
                                                                            .Select(cc => new
                                                                            {
                                                                                LedgerId = cc.LedgerID,
                                                                                DrAmount = cc.DrAmount,
                                                                                CrAmount = cc.CrAmount,
                                                                                TransactionDate = cc.ReferenceDate
                                                                            }).ToList();

                    // Calculating Opening Balance Of The Report
                    decimal openingBalanceAmount = previousTransactions.Sum(cc => cc.DrAmount) - previousTransactions.Sum(cc => cc.CrAmount);
                    openingBalanceAmount = Math.Round(openingBalanceAmount, 2, MidpointRounding.ToEven);
                    reportRow.TransactionDate = startDate;
                    reportRow.StrTransactionDate = startDate.ToString("dd/MMM/yyyy");
                    if (openingBalanceAmount >= 0)
                    {
                        reportRow.DebitAmount = openingBalanceAmount;
                        reportRow.StrDebitAmount = openingBalanceAmount.ToString();
                    }
                    else
                    {
                        reportRow.CreditAmount = openingBalanceAmount;
                        reportRow.StrCreditAmount = openingBalanceAmount.ToString();
                    }

                    reportRow.BalanceAmount = openingBalanceAmount;
                    reportRow.StrBalanceAmount = openingBalanceAmount.ToString();
                    reportRow.Particulars = "Opening Balance";
                    lstResultCashBookReportModel.Add(reportRow);
                    string LedgerName = "";
                    var LedgerDetail = db.Tbl_Ledger.Where(dd => dd.LedgerID == ledgerId).FirstOrDefault();
                    if (LedgerDetail != null)
                    {
                        LedgerName = LedgerDetail.LedgerAccountName;
                    }
                    // Getting Transactions Between The Dates
                    var ledgerTransactions = db.Tbl_LedgerTransaction.Where(cc => cc.LedgerID == ledgerId && SiteCode == cc.SiteCode
                                                                                                   && EntityFunctions.TruncateTime(cc.ReferenceDate) >= startDate
                                                                                                   && EntityFunctions.TruncateTime(cc.ReferenceDate) <= endDate).ToList();
                    var ledgerTransactionsCr = db.Tbl_LedgerTransaction.Where(cc => EntityFunctions.TruncateTime(cc.ReferenceDate) >= startDate && SiteCode == cc.SiteCode
                                                                                                   && EntityFunctions.TruncateTime(cc.ReferenceDate) <= endDate && cc.VoucherTypeID == 2).ToList();

                    decimal balanceAmount = openingBalanceAmount;
                    int row = 0;
                    foreach (var ledgerTransaction in ledgerTransactions)
                    {
                        decimal LedgerTransactionID = ledgerTransaction.LedgerTransactionID;
                        string Particulars = "";
                        DataTable dt = ERPDAL.ShowResult.FetchDataTable("exec usp_GetParticular " + LedgerTransactionID + "");
                        if (dt.Rows.Count > 0)
                        {
                            Particulars = dt.Rows[0]["Particulars"].ToString();
                        }
                        var ld = ledgerTransactionsCr[row].LedgerID;
                        balanceAmount = ledgerTransaction.DrAmount > 0 ?
                                                                  balanceAmount + ledgerTransaction.DrAmount :
                                                                  balanceAmount - ledgerTransaction.CrAmount;
                        reportRow = new CashBookReportModel();
                        reportRow.BalanceAmount = balanceAmount;
                        reportRow.StrBalanceAmount = balanceAmount.ToString();
                        reportRow.TransactionDate = ledgerTransaction.ReferenceDate;
                        reportRow.VoucherNo = ledgerTransaction.ReferenceNo;
                        reportRow.StrTransactionDate = ledgerTransaction.ReferenceDate.ToString("dd/MMM/yyyy");
                        reportRow.DebitAmount = ledgerTransaction.DrAmount;
                        reportRow.StrDebitAmount = ledgerTransaction.DrAmount > 0 ? ledgerTransaction.DrAmount.ToString() : string.Empty;
                        reportRow.CreditAmount = ledgerTransaction.CrAmount;
                        reportRow.StrCreditAmount = ledgerTransaction.CrAmount > 0 ? ledgerTransaction.CrAmount.ToString() : string.Empty;
                        reportRow.VoucherType = ledgerTransaction.Tbl_VoucherType.VoucherTypeName;
                        reportRow.Particulars = Particulars;

                        //var LedgerId = db.Tbl_LedgerTransaction.Where(ll => ll.ReferenceNo == ledgerTransaction.ReferenceNo && ll.VoucherTypeID == 2 && ll.led).FirstOrDefault();
                        //var LedgerTransactionDetail = db.Tbl_Ledger.Where(dd => dd.LedgerID == ledgerTransaction.LedgerID).FirstOrDefault();
                        //if (ledgerTransaction.CrAmount > 0)
                        //{
                        //    reportRow.Particulars = "Being " + LedgerTransactionDetail.LedgerAccountName + " Credited";
                        //}
                        //if (ledgerTransaction.DrAmount > 0)
                        //{
                        //    reportRow.Particulars = "Being " + LedgerTransactionDetail.LedgerAccountName + " Debeted";
                        //}
                        lstResultCashBookReportModel.Add(reportRow);
                        row++;
                    }
                    reportRow = new CashBookReportModel();
                    reportRow.TransactionDate = endDate;
                    reportRow.StrTransactionDate = endDate.ToString("dd/MMM/yyyy");
                    if (balanceAmount >= 0)
                    {
                        reportRow.DebitAmount = balanceAmount;
                        reportRow.StrDebitAmount = balanceAmount.ToString();
                    }
                    else
                    {
                        reportRow.CreditAmount = balanceAmount;
                        reportRow.StrCreditAmount = balanceAmount.ToString();
                    }
                    reportRow.Particulars = "Closing Balance";
                    lstResultCashBookReportModel.Add(reportRow);
                    return lstResultCashBookReportModel;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CashBookReportModel>(); }
        }
        #endregion

        #region [Get Item Inventory Report]
        /// <summary>
        /// Data Provider - Get Item Inventory Report
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="pk_ItemId"></param>
        /// <returns></returns>
        public List<CashBookReportModel> GetItemInventoryReport(DateTime startDate, DateTime endDate, decimal pk_ItemId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    startDate = startDate.Date; endDate = endDate.Date;
                    List<CashBookReportModel> lstResultCashBookReportModel = new List<CashBookReportModel>();
                    CashBookReportModel reportRow = new CashBookReportModel();
                    var previousTransactions = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == pk_ItemId && cc.SiteId == SiteCode
                                                               && EntityFunctions.TruncateTime(cc.CreatedDate) < startDate)
                                                                            .Select(cc => new
                                                                            {
                                                                                PkItemId = cc.Pk_ItemId,
                                                                                DrAmount = cc.InwardQuantity,
                                                                                CrAmount = cc.OutwardQuantity,
                                                                                TransactionDate = cc.CreatedDate
                                                                            }).ToList();

                    // Calculating Opening Balance Of The Report
                    decimal openingInventoryBalance = previousTransactions.Sum(cc => cc.DrAmount) - previousTransactions.Sum(cc => cc.CrAmount);
                    openingInventoryBalance = Math.Round(openingInventoryBalance, 2, MidpointRounding.ToEven);
                    reportRow.TransactionDate = startDate;
                    reportRow.StrTransactionDate = startDate.ToString("dd/MMM/yyyy");
                    if (openingInventoryBalance >= 0)
                    {
                        //reportRow.DebitAmount = openingInventoryBalance;
                        //reportRow.StrDebitAmount = openingInventoryBalance.ToString();
                        reportRow.InwardQunatity = openingInventoryBalance;
                        reportRow.StrInwardQunatity = openingInventoryBalance.ToString();
                    }
                    else
                    {
                        //reportRow.CreditAmount = openingInventoryBalance;
                        //reportRow.StrCreditAmount = openingInventoryBalance.ToString();
                        reportRow.OutwardQunatity = openingInventoryBalance;
                        reportRow.StrOutwardQunatity = openingInventoryBalance.ToString();
                    }

                    // reportRow.BalanceAmount = openingInventoryBalance;
                    reportRow.BalanceQuantity = openingInventoryBalance;

                    // reportRow.StrBalanceAmount = openingInventoryBalance.ToString();
                    reportRow.StrBalanceQuantity = openingInventoryBalance.ToString();
                    reportRow.Particulars = "Opening Balance";
                    lstResultCashBookReportModel.Add(reportRow);

                    // Getting Transactions Between The Dates
                    var inventoryTransactions = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == pk_ItemId && cc.SiteId == SiteCode
                                                                                                   && EntityFunctions.TruncateTime(cc.CreatedDate) >= startDate
                                                                                                   && EntityFunctions.TruncateTime(cc.CreatedDate) <= endDate).ToList();
                    decimal balanceQuantity = openingInventoryBalance;
                    foreach (var inventoryTransaction in inventoryTransactions)
                    {
                        balanceQuantity = inventoryTransaction.InwardQuantity > 0 ?
                                                                  balanceQuantity + inventoryTransaction.InwardQuantity :
                                                                  balanceQuantity - inventoryTransaction.OutwardQuantity;
                        reportRow = new CashBookReportModel();
                        // reportRow.BalanceAmount = balanceAmount;
                        reportRow.BalanceQuantity = balanceQuantity;
                        //reportRow.StrBalanceAmount = balanceQuantity.ToString();
                        reportRow.StrBalanceQuantity = balanceQuantity.ToString();
                        reportRow.TransactionDate = inventoryTransaction.CreatedDate;
                        // reportRow.VoucherNo = ledgerTransaction.ReferenceNo;
                        reportRow.StrTransactionDate = inventoryTransaction.CreatedDate.ToString("dd/MMM/yyyy");


                        //reportRow.DebitAmount = inventoryTransaction.InwardQuantity;
                        //reportRow.StrDebitAmount = inventoryTransaction.InwardQuantity > 0 ? inventoryTransaction.InwardQuantity.ToString() : string.Empty;
                        //reportRow.CreditAmount = inventoryTransaction.OutwardQuantity;
                        //reportRow.StrCreditAmount = inventoryTransaction.OutwardQuantity > 0 ? inventoryTransaction.OutwardQuantity.ToString() : string.Empty;

                        reportRow.InwardQunatity = inventoryTransaction.InwardQuantity;
                        reportRow.StrInwardQunatity = inventoryTransaction.InwardQuantity > 0 ? inventoryTransaction.InwardQuantity.ToString() : string.Empty;
                        reportRow.OutwardQunatity = inventoryTransaction.OutwardQuantity;
                        reportRow.StrOutwardQunatity = inventoryTransaction.OutwardQuantity > 0 ? inventoryTransaction.OutwardQuantity.ToString() : string.Empty;


                        //reportRow.VoucherType = ledgerTransaction.Tbl_VoucherType.VoucherTypeName;
                        reportRow.Particulars = db.tbl_Item.Where(cc => cc.Pk_ItemId == inventoryTransaction.Pk_ItemId).Select(cc => cc.Item).FirstOrDefault();
                        lstResultCashBookReportModel.Add(reportRow);
                    }
                    reportRow = new CashBookReportModel();
                    reportRow.TransactionDate = endDate;
                    reportRow.StrTransactionDate = endDate.ToString("dd/MMM/yyyy");
                    if (balanceQuantity >= 0)
                    {
                        //reportRow.DebitAmount = balanceAmount;
                        //reportRow.StrDebitAmount = balanceAmount.ToString();

                        reportRow.InwardQunatity = balanceQuantity;
                        reportRow.StrInwardQunatity = balanceQuantity.ToString();
                    }
                    else
                    {
                        //reportRow.CreditAmount = balanceAmount;
                        //reportRow.StrCreditAmount = balanceAmount.ToString();
                        reportRow.OutwardQunatity = balanceQuantity;
                        reportRow.StrOutwardQunatity = balanceQuantity.ToString();
                    }
                    reportRow.Particulars = "Closing Balance";
                    lstResultCashBookReportModel.Add(reportRow);
                    return lstResultCashBookReportModel;
                }

            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CashBookReportModel>(); }
        }
        #endregion

        public List<SummaryReportModel> GetEODSummaryReport(string siteId, DateTime startDate, DateTime endDate)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {

                    List<SummaryReportModel> result = (from consolidate in db.tbl_ConsolidateFile
                                                       join deoConsolidate in db.tbl_CStore on consolidate.SaleDocDate equals deoConsolidate.SaleDocDate
                                                       join cashpayout in db.tbl_EODCashOut on consolidate.SaleDocDate equals cashpayout.TransactionDocDate
                                                       where consolidate.SiteId == siteId &&
                                                       EntityFunctions.TruncateTime(consolidate.SaleDocDate) >= EntityFunctions.TruncateTime(startDate)
                                                       && EntityFunctions.TruncateTime(consolidate.SaleDocDate) <= EntityFunctions.TruncateTime(endDate)
                                                       select new SummaryReportModel
                                                       {
                                                           Date = consolidate.SaleDate,
                                                           CStoreSale = deoConsolidate.CStoreSale ?? 0M,
                                                           Discount = deoConsolidate.Discounts ?? 0M,
                                                           FuelSaleAmount = consolidate.FuelSaleAmount ?? 0M,
                                                           GST = 0M,
                                                           DepositLevy = 0M,
                                                           Tax = deoConsolidate.Tax ?? 0M,
                                                           TotalAmount = deoConsolidate.CStoreSale ?? 0M + deoConsolidate.FuelSale ?? 0M
                                                           + deoConsolidate.Tax ?? 0M,
                                                           AirMilesCash = deoConsolidate.AirMilesCash ?? 0M,
                                                           CashforBankDeposit = consolidate.ActualBankDrop ?? 0M,
                                                           CashDriveAway = 0M,
                                                           ActualShort = 0M,
                                                           DebitCredit = deoConsolidate.Debit ?? 0M + deoConsolidate.Credit ?? 0M,
                                                           LottoWinnerGiftCard = deoConsolidate.LotteryWinnerPO ?? 0M,
                                                           TotalAmount2 = deoConsolidate.AirMilesCash ?? 0M + consolidate.ActualBankDrop ?? 0M
                                                           + 0M + (deoConsolidate.Debit ?? 0M + deoConsolidate.Credit ?? 0M) + deoConsolidate.LotteryWinnerPO ?? 0M,
                                                           DifferenceSale = (deoConsolidate.AirMilesCash ?? 0M + consolidate.ActualBankDrop ?? 0M
                                                           + 0M + (deoConsolidate.Debit ?? 0M + deoConsolidate.Credit ?? 0M) + deoConsolidate.LotteryWinnerPO ?? 0M)
                                                           - (deoConsolidate.CStoreSale ?? 0M + deoConsolidate.FuelSale ?? 0M + deoConsolidate.Tax ?? 0M),
                                                           CashPayoutforStorePurchases = cashpayout.CashPayOutFromTill ?? 0M,
                                                           CashLottoPayout = cashpayout.CashLottoPayOutFromTill ?? 0M,
                                                           CashPaidforStorePurchases = cashpayout.CashPaidToStorePurchase ?? 0M,
                                                           CashPaidtothirdpartiesemployee = cashpayout.CashPaidToEmployee ?? 0M,
                                                           CashPaidtoMgtDeepakRicky = cashpayout.CashPaidToManagement ?? 0M,
                                                           CashShortaddedtoChange = cashpayout.CashShortAddedChange ?? 0M,
                                                           GiftCertificateUSdollar = cashpayout.GiftCertificateUSDollar ?? 0M,
                                                           CashReceived = cashpayout.CashRecieved,
                                                           TotalLottopayout = 0M,
                                                           BalanceleftforBankDeposit = 0M,
                                                           ActualBankDeposit = consolidate.ActualBankDrop ?? 0M,
                                                       }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SummaryReportModel>(); }
        }

        #region [Get Car Wash Report]
        /// <summary>
        /// Data Provider - Get Car Wash Report
        /// </summary>
        /// <param name="toDate"></param>
        /// <param name="fromDate"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        public List<CarWashModel> GetCarWashReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    var Month = Convert.ToDateTime(DateTime.Now).Month;
                    List<CarWashModel> lstCarWashModel = new List<CarWashModel>();
                    var result = db.tbl_CarWash.Select(cc => new
                    {
                        SiteCode = cc.SiteCode,
                        Date = cc.Date,
                        Total = cc.Total,
                        GSTCollected = cc.GSTCollected
                    }).ToList();
                    lstCarWashModel = result.AsEnumerable().Where(e => (e.SiteCode == siteCode || siteCode == "") &&
                    ((e.Date >= fromDate && e.Date <= toDate) || (fromDate == null && toDate == null))
                    ).Select(x => new CarWashModel()
                    {
                        CarWashDate = x.Date?.ToString("yyyy-MMM-dd"),
                        TotalCarWashSale = Convert.ToString(x.Total),
                        GSTCollected = Convert.ToString(x.GSTCollected)
                    }).ToList();
                    return lstCarWashModel;
                }

            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CarWashModel>(); }
        }
        #endregion

        #region [Get CStoreSale Report]
        /// <summary>
        /// Data Provider - Get CStoreSale Report
        /// </summary>
        /// <param name="SiteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CStoreReportModel> GetCStoreSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {

                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    // This code will send CStore Monthly Report
                    if (reportType == ReportTypeEnum.CStoreMonthlyReport)
                        return ExecuteCommonReportProcedure<CStoreReportModel>(reportType, siteCode, "", fromDate, toDate);


                    // This code will send CStore Daily Report
                    return db.TenderDetails.Where(cc => cc.SiteCode == siteCode || siteCode == "").AsEnumerable()
                                    .Where(cc => (toDate == null || cc.SaleDocDate <= toDate) &&
                                    (fromDate == null || cc.SaleDocDate >= fromDate))
                                    .Select(cc => new CStoreReportModel()
                                    {
                                        SaleDocDate = cc.SaleDocDate,
                                        CStoreDate = cc.SaleDocDate.ToString("yyyy-MMM-dd"),
                                        TotalCStoreSale = cc.CStoreSale.ToString(),
                                        GSTCollected = cc.GSTCollected.ToString(),
                                        PSTCollected = cc.PSTCollected.ToString()
                                    })
                                    .OrderBy(cc => cc.SaleDocDate)
                                    .ToList();
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CStoreReportModel>(); }
        }
        #endregion
        public List<TenderDetailParkModel> GetFuelReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {

                    return db.TenderDetailsParks.Where(cc => cc.SiteCode == siteCode || siteCode == "").AsEnumerable()
                                    .Where(cc => (toDate == null || cc.SaleDocDate <= toDate) &&
                                    (fromDate == null || cc.SaleDocDate >= fromDate))
                                    .Select(cc => new TenderDetailParkModel()
                                    {
                                        StrSessionDate = cc.StrSessionDate,
                                        TotalFuelSale = cc.TotalFuelSale ?? 0M,
                                        TotalVolume = cc.TotalFuelVolume ?? 0M,
                                        FuelCommission = cc.FuelCommission ?? 0M,
                                        GSTFuelCommision = cc.GstReceivedOnFuelCommission ?? 0M,

                                        TotalNonCashTransaction = cc.TotalNonCashTransaction ?? 0M,
                                        GiftCardSale = cc.GiftCardSale ?? 0M,
                                        RentableSaleGMRent = cc.RentableSaleGMRent ?? 0M,
                                        CigaretteSale = cc.CigaretteSale ?? 0M,
                                        CarWashRent = cc.CarWashRent ?? 0M,
                                        TotalGstPaidOnRentableSales = cc.TotalGstPaidOnRentableSales ?? 0M,
                                        SkipRent = cc.SkipRent ?? 0M,
                                        SkipRentGST = cc.SkipRentGST ?? 0M,
                                        UberEatsRent = cc.UberEatsRent ?? 0M,
                                        UberEatsGst = cc.UberEatsGst ?? 0M,
                                        DoordashRent = cc.DoordashRent ?? 0M,
                                        DoordashRentGst = cc.DoordashRentGst ?? 0M,
                                        SkipUberDoordashAdjustments = cc.SkipUberDoordashAdjustments ?? 0M,
                                        SkipCstoreSaleandGstRefund = cc.SkipCstoreSaleandGstRefund ?? 0M,
                                        DoordashCstoreSaleandGstRefund = cc.DoordashCstoreSaleandGstRefund ?? 0M,
                                        UberCstoreSaleandGstRefund = cc.UberCstoreSaleandGstRefund ?? 0M,
                                        OtherCharges = cc.OtherCharges ?? 0M,
                                        OtherCredits = cc.OtherCredits ?? 0M,
                                        TotalSettlementfromPDI = cc.TotalSettlementfromPDI ?? 0M,
                                        EFTNotification = cc.EFTNotification ?? 0M,
                                        FuelSale = cc.FuelSale ?? 0M,
                                        TotalPOS = cc.TotalPOS ?? 0M,
                                        TotalFuelVolumeLiters = cc.TotalFuelVolumeLiters ?? 0M,
                                        JournieFuelMerchReimbursement = cc.JournieFuelMerchReimbursement ?? 0M,
                                        DifferencePOS = cc.DifferencePOS ?? 0M,
                                        TotalDailyRent = cc.TotalDailyRent ?? 0M,
                                        TotalDailyCharges = cc.TotalDailyCharges ?? 0M,
                                        TotalDailyCredits = cc.TotalDailyCredits ?? 0M,
                                        Settlements = cc.Settlements ?? 0M,
                                        DifferenceSettlements = cc.DifferenceSettlements ?? 0M,
                                        DifferenceEFTNotifications = cc.DifferenceEFTNotifications ?? 0M,
                                        GrandTotalGSTPaid = cc.GrandTotalGSTPaid ?? 0M
                                    })
                                    .ToList();
                }

            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<TenderDetailParkModel>(); }
        }

        #region [Get CashSettlement Report]
        /// <summary>
        /// Get CashSettlement Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CashPayoutModel> GetCashSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {

                    // This code will send Cash Settlement Mothly Report
                    if (reportType == ReportTypeEnum.CashSettlementMonthlyReport)
                        return ExecuteCommonReportProcedure<CashPayoutModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Cash Settlement Daily Report
                    return db.tbl_EODCashOut.Where(cc => cc.SiteId == siteCode || siteCode == "").AsEnumerable()
                                    .Where(cc => (toDate == null || cc.TransactionDocDate <= toDate) &&
                                    (fromDate == null || cc.TransactionDocDate >= fromDate))
                                    .Select(cc => new CashPayoutModel()
                                    {

                                        TransactionDocDate = cc.TransactionDocDate,
                                        StrTransactionDocDate = cc.TransactionDocDate.ToString("yyyy-MM-dd"),
                                        PaymentBy = cc.PaymentBy,
                                        CashRecieved = cc.CashRecieved,
                                        AvailableCashToDepositInBank = cc.AvailableCashToDepositInBank ?? 0M,
                                        ActualBankDeposit = cc.ActualBankDeposit ?? 0M,
                                        CashPayOutFromTill = cc.CashPayOutFromTill ?? 0M,
                                        CashPayoutFromDrawer = cc.CashPayoutFromDrawer ?? 0M,
                                        CashLottoPayOutFromTill = cc.CashLottoPayOutFromTill ?? 0M,
                                        TotalPayout = cc.TotalPayout ?? 0M,
                                        CashPaidToStorePurchase = cc.CashPaidToStorePurchase ?? 0M,
                                        CashPaidToEmployee = cc.CashPaidToEmployee ?? 0M,
                                        CashPaidToManagement = cc.CashPaidToManagement ?? 0M,
                                        CashShortAddedChange = cc.CashShortAddedChange ?? 0M,
                                        TotalInternalCashPaid = cc.TotalInternalCashPaid ?? 0M,
                                        CashPaidToEmmployeeName = cc.CashPaidToEmmployeeName,
                                        CashPaidToManagementName = cc.CashPaidToManagementName,
                                        GiftCertificateUSDollar = cc.GiftCertificateUSDollar ?? 0M,
                                        GrandTotalCashPaid = cc.GrandTotalCashPaid ?? 0M,
                                        ToSafeDrop = cc.ToSafeDrop ?? 0M,
                                        CashInHand = cc.CashInHand ?? 0M,
                                        Difference = cc.Difference ?? 0M,
                                        CashOnHand = cc.CashOnHand ?? 0M,
                                        CashReceivedRentOther = cc.CashReceivedRentOther ?? 0M,
                                        CarWash = cc.CarWash ?? 0M
                                    })
                                    .OrderBy(cc => cc.TransactionDocDate)
                                    .ToList();
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CashPayoutModel>(); }
        }
        #endregion

        #region [Get Employee Payment Report]
        /// <summary>
        /// Get Employee Payment Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="empId"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CashPayoutModel> GetEmployeePaymentReport(ReportTypeEnum reportType, string siteCode = "", string empId = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                try
                {
                    // This code will send Employee Payment Mothly Report
                    if (reportType == ReportTypeEnum.EmployeePaymentMonthlyReport)
                        return ExecuteCommonReportProcedure<CashPayoutModel>(reportType, siteCode, empId, fromDate, toDate);
                    // This code will send Employee Payment Daily Report
                    List<CashPayoutModel> lstEmpCashOut = db.sp_Report(1, siteCode, empId, fromDate, toDate)
                                .Select(cc => new CashPayoutModel
                                {
                                    TransactionDocDate = cc.TransactionDocDate,
                                    StrTransactionDocDate = cc.TransactionDocDate.ToString("yyyy-MM-dd"),
                                    PaymentBy = cc.PaymentBy,
                                    CashPaidToEmmployeeName = cc.EmpName,
                                    CashPaidToEmployee = cc.CashPaidToEmployee ?? 0M,
                                    SiteName = cc.SiteId
                                })
                                .OrderBy(cc => cc.TransactionDocDate)
                                .ToList();
                    return lstEmpCashOut;
                }
                catch (Exception ex)
                {
                    return new List<CashPayoutModel>();
                }
            }

        }
        #endregion

        #region [Get Car Wash Detailed Report]
        /// <summary>
        /// Data Provider - Get Car Wash Report
        /// </summary>
        /// <param name="toDate"></param>
        /// <param name="fromDate"></param>
        /// <returns></returns>
        public List<CarsWashModel> GetDetailedCarWashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    // This code will send CarWash Detailed Mothly Report
                    if (reportType == ReportTypeEnum.CarWashDetailedMonthlyReport)
                        return ExecuteCommonReportProcedure<CarsWashModel>(reportType, siteCode, "", fromDate, toDate);

                    List<CarsWashModel> lstCarWash = db.sp_DetailedCarWashReport(siteCode, fromDate, toDate)
                                .Select(cc => new CarsWashModel
                                {
                                    StrDate = cc.Date?.ToString("yyyy-MM-dd"),
                                    ItemSalePos = cc.ItemSalePos ?? 0M,
                                    GSTCollected = cc.GSTCollected ?? 0M,
                                    TotalSalePos = cc.TotalSalePos ?? 0M,
                                    TotalPos = cc.TotalPos ?? 0M,
                                    TapWashPayment = cc.TapWashPayment ?? 0M,
                                    CanadianCash = cc.CanadianCash ?? 0M,
                                    Diff = cc.Diff ?? 0M,
                                    AutomativeProdOther = cc.AutomativeProdOther ?? 0M,
                                    GSTOnAutomative = cc.GSTOnAutomative ?? 0M,
                                    TapWash = cc.TapWash ?? 0M,
                                    OneMinCarWash = cc.OneMinCarWash ?? 0M,
                                    GSTOnOneMinCarWash = cc.GSTOnOneMinCarWash ?? 0M,
                                    Total = cc.Total ?? 0M,
                                    SaleDiff = cc.SaleDiff ?? 0M,
                                    DummyCoinSold = cc.DummyCoinSold ?? 0M,
                                    CarWashMoneyCoins = cc.CarWashMoneyCoins ?? 0M,
                                    DummyCoins = cc.DummyCoins ?? 0M,
                                    TotalCoins = cc.TotalCoins ?? 0M,
                                    CashDiff = cc.CashDiff ?? 0M,
                                    SiteName = cc.SiteName,
                                    AccupumpTapWash = cc.AccupumpTapWash ?? 0M,
                                    AccupumpCashIncomeIncludeDummy = cc.AccupumpCashIncomeIncludeDummy ?? 0M,
                                    DiffCashAccuVSActual = cc.DiffCashAccuVSActual ?? 0M,
                                    CarwasRentPDI = cc.CarwasRentPDI ?? 0M,
                                    CarwashRentCalculation = cc.CarwashRentCalculation ?? 0M,
                                    CarwashDiffLast = cc.CarwashDiffLast ?? 0M,
                                    TotalCarWashSale = cc.TotalCarWashSale ?? 0M
                                }).ToList();
                    return lstCarWash;
                }

            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CarsWashModel>(); }
        }
        #endregion

        #region [Get Fuel Commission Report]
        /// <summary>
        /// Data Provider - Get Fuel Commission Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<FuelCommissionReportModel> GetFuelCommissionReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {

                if (reportType == ReportTypeEnum.Mothly)
                {
                    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                    {
                        return db.sp_FuelCommissionReport((int)reportType, siteCode, fromDate, toDate)
                                                .Select(cc => new FuelCommissionReportModel
                                                {
                                                    MonthName = cc.MonthName,
                                                    SumOfTotalFuelSale = cc.SumTotalFuelSale ?? 0M,
                                                    SumOfTotalFuelVolume = cc.SumTotalFuelVolume ?? 0M,
                                                    SumOfTotalFuelCommission = cc.SumTotalFuelCommission ?? 0M,
                                                    SumOfGSTReceivedOnFC = cc.SumTotalGstReceivedOnFuelCommission ?? 0M
                                                }).ToList();
                    }
                }

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
              };
                var _proc = @"sp_FuelCommissionReport @spTypeId,@SiteCode,@FromDate,@ToDate";
                var result = ExecuteSQLQueryToList<FuelCommissionReportModel>(_proc, sqlparams);
                result.ForEach(cc => cc.StrTransactionDate = cc.TransactionDate.ToString("yyyy-MM-dd"));
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<FuelCommissionReportModel>(); }
        }
        #endregion

        #region [Execute Common Report Procedure]
        /// <summary>
        /// Execute Common Report Procedure
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        private List<T> ExecuteCommonReportProcedure<T>(ReportTypeEnum reportType, string siteCode = "", string empId = "",
                                                       DateTime? fromDate = null, DateTime? toDate = null) where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };
            var _proc = @"sp_Report @spTypeId,@SiteCode,@EmployeeId,@FromDate,@ToDate";
            return ExecuteSQLQueryToList<T>(_proc, sqlparams);
        }
        #endregion

        #region [Get Fuel Report]
        /// <summary>
        /// Data Provider - Get Fuel Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<TenderDetailParkModel> GetFuelReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    // This code will send Fuel Mothly Report
                    if (reportType == ReportTypeEnum.FuelMonthlyReport)
                        return ExecuteCommonReportProcedure<TenderDetailParkModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Fuel Daily Report
                    return db.TenderDetailsParks.Where(cc => cc.SiteCode == siteCode || siteCode == "").AsEnumerable()
                                                   .Where(cc => (toDate == null || cc.SaleDocDate <= toDate) &&
                                                   (fromDate == null || cc.SaleDocDate >= fromDate))
                                                   .Select(cc => new TenderDetailParkModel()
                                                   {
                                                       StrSessionDate = cc.StrSessionDate,
                                                       TotalFuelSale = cc.TotalFuelSale ?? 0M,
                                                       TotalVolume = cc.TotalFuelVolume ?? 0M,
                                                       FuelCommission = cc.FuelCommission ?? 0M,
                                                       GSTFuelCommision = cc.GstReceivedOnFuelCommission ?? 0M,
                                                   })
                                                   .ToList();
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<TenderDetailParkModel>(); }
        }
        #endregion

        #region [Get Car Wash Report]
        /// <summary>
        /// Data Provider - Get Car Wash Report
        /// </summary>
        /// <param name="toDate"></param>
        /// <param name="fromDate"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        public List<CarWashModel> GetCarWashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {

                // This code will send Fuel Mothly Report
                if (reportType == ReportTypeEnum.CarWashMonthlyReport)
                    return ExecuteCommonReportProcedure<CarWashModel>(reportType, siteCode, "", fromDate, toDate);

                // This code will send Fuel Daily Report
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    var Month = Convert.ToDateTime(DateTime.Now).Month;
                    List<CarWashModel> lstCarWashModel = new List<CarWashModel>();
                    var result = db.tbl_CarWash.Select(cc => new
                    {
                        SiteCode = cc.SiteCode,
                        Date = cc.Date,
                        Total = cc.Total,
                        GSTCollected = cc.GSTCollected
                    }).ToList();
                    lstCarWashModel = result.AsEnumerable().Where(e => (e.SiteCode == siteCode || siteCode == "") &&
                    ((e.Date >= fromDate && e.Date <= toDate) || (fromDate == null && toDate == null))
                    ).Select(x => new CarWashModel()
                    {
                        TransactionDate = x.Date,
                        SiteCode = x.SiteCode,
                        CarWashDate = x.Date?.ToString("yyyy-MMM-dd"),
                        TotalCarWashSale = Convert.ToString(x.Total),
                        GSTCollected = Convert.ToString(x.GSTCollected)
                    }).OrderBy(cc => cc.TransactionDate).ToList();
                    return lstCarWashModel;
                }

            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CarWashModel>(); }
        }
        #endregion
        #region [Get Rent Report]
        /// <summary>
        /// Data Provider - Get Rent Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<RentReportModel> GetRentReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {

                if (reportType == ReportTypeEnum.Mothly)
                {
                    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                    {
                        return db.sp_RentReport((int)reportType, siteCode, fromDate, toDate)
                                                .Select(cc => new RentReportModel
                                                {
                                                    MonthName = cc.MonthName,
                                                    SumTotalDailyRent = cc.SumTotalDailyRent ?? 0M,
                                                    SumGrandTotalGSTPaid = cc.SumGrandTotalGSTPaid ?? 0M
                                                }).ToList();
                    }
                }

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
              };
                var _proc = @"sp_RentReport @spTypeId,@SiteCode,@FromDate,@ToDate";
                var result = ExecuteSQLQueryToList<RentReportModel>(_proc, sqlparams);
                result.ForEach(cc => cc.StrTransactionDate = cc.TransactionDate.ToString("yyyy-MM-dd"));
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<RentReportModel>(); }
        }
        #endregion
        #region [Get Electronic Settlement Report]
        /// <summary>
        /// Data Provider - Get Electronic Settlement Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<TenderDetailParkModel> GetElectronicSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    // This code will send Electronic Settlement Mothly Report
                    if (reportType == ReportTypeEnum.ElectronicSettlementReport)
                        return ExecuteCommonReportProcedure<TenderDetailParkModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Electronic Settlement Daily Report
                    return db.TenderDetailsParks.Where(cc => cc.SiteCode == siteCode || siteCode == "").AsEnumerable()
                                  .Where(cc => (toDate == null || cc.SaleDocDate <= toDate) &&
                                  (fromDate == null || cc.SaleDocDate >= fromDate))
                                  .Select(cc => new TenderDetailParkModel()
                                  {
                                      StrSessionDate = cc.StrSessionDate,
                                      SiteCode = cc.SiteCode,
                                      TotalFuelSale = cc.TotalFuelSale ?? 0M,
                                      TotalVolume = cc.TotalFuelVolume ?? 0M,
                                      FuelCommission = cc.FuelCommission ?? 0M,
                                      GSTFuelCommision = cc.GstReceivedOnFuelCommission ?? 0M,

                                      TotalNonCashTransaction = cc.TotalNonCashTransaction ?? 0M,
                                      GiftCardSale = cc.GiftCardSale ?? 0M,
                                      RentableSaleGMRent = cc.RentableSaleGMRent ?? 0M,
                                      CigaretteSale = cc.CigaretteSale ?? 0M,
                                      CarWashRent = cc.CarWashRent ?? 0M,
                                      TotalGstPaidOnRentableSales = cc.TotalGstPaidOnRentableSales ?? 0M,
                                      SkipRent = cc.SkipRent ?? 0M,
                                      SkipRentGST = cc.SkipRentGST ?? 0M,
                                      UberEatsRent = cc.UberEatsRent ?? 0M,
                                      UberEatsGst = cc.UberEatsGst ?? 0M,
                                      DoordashRent = cc.DoordashRent ?? 0M,
                                      DoordashRentGst = cc.DoordashRentGst ?? 0M,
                                      SkipUberDoordashAdjustments = cc.SkipUberDoordashAdjustments ?? 0M,
                                      SkipCstoreSaleandGstRefund = cc.SkipCstoreSaleandGstRefund ?? 0M,
                                      DoordashCstoreSaleandGstRefund = cc.DoordashCstoreSaleandGstRefund ?? 0M,
                                      UberCstoreSaleandGstRefund = cc.UberCstoreSaleandGstRefund ?? 0M,
                                      OtherCharges = cc.OtherCharges ?? 0M,
                                      OtherCredits = cc.OtherCredits ?? 0M,
                                      TotalSettlementfromPDI = cc.TotalSettlementfromPDI ?? 0M,
                                      EFTNotification = cc.EFTNotification ?? 0M,
                                      FuelSale = cc.FuelSale ?? 0M,
                                      TotalPOS = cc.TotalPOS ?? 0M,
                                      TotalFuelVolumeLiters = cc.TotalFuelVolumeLiters ?? 0M,
                                      JournieFuelMerchReimbursement = cc.JournieFuelMerchReimbursement ?? 0M,
                                      DifferencePOS = cc.DifferencePOS ?? 0M,
                                      TotalDailyRent = cc.TotalDailyRent ?? 0M,
                                      TotalDailyCharges = cc.TotalDailyCharges ?? 0M,
                                      TotalDailyCredits = cc.TotalDailyCredits ?? 0M,
                                      Settlements = cc.Settlements ?? 0M,
                                      DifferenceSettlements = cc.DifferenceSettlements ?? 0M,
                                      DifferenceEFTNotifications = cc.DifferenceEFTNotifications ?? 0M,
                                      GrandTotalGSTPaid = cc.GrandTotalGSTPaid ?? 0M
                                  })
                                  .ToList();
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<TenderDetailParkModel>(); }
        }
        #endregion
        public string GetSiteNameByCode(string code)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                string name = db.tbl_Site.Where(cc => cc.SiteCode == code).Select(cc => cc.SiteName).FirstOrDefault();
                return name;
            }
        }
        #region [Get Invoice Report]
        /// <summary>
        /// Data Provider - Get Invoice Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<InvoiceRportModel> GetInvoiceReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                if (reportType == ReportTypeEnum.InvoiceMonthlyReport)
                {
                    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                    {
                        return ExecuteCommonReportProcedure<InvoiceRportModel>(reportType, siteCode, "", fromDate, toDate);
                    }
                }
                else
                {
                    return ExecuteCommonReportProcedure<InvoiceRportModel>(ReportTypeEnum.InvoiceDailyReport, siteCode, "", fromDate, toDate);
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<InvoiceRportModel>(); }
        }

        public List<TenderDetailModel> GetPSTReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                try
                {
                    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                    {
                        // This code will send PST Mothly Report
                        if (reportType == ReportTypeEnum.PSTMonthlyReport)
                            return ExecuteCommonReportProcedure<TenderDetailModel>(reportType, siteCode, "", fromDate, toDate);

                        // This code will send PST Daily Report
                        var result = from tender in db.TenderDetails.Where(cc => cc.SiteCode == siteCode || siteCode == "").AsEnumerable()
                                                       .Where(cc => (toDate == null || cc.SaleDocDate <= toDate) &&
                                                       (fromDate == null || cc.SaleDocDate >= fromDate))

                                     join site in db.tbl_Site
                                     on tender.SiteCode equals site.SiteCode
                                     select new TenderDetailModel()
                                     {
                                         PSTCollected = tender.PSTCollected ?? 0M,
                                         StrDate = tender.SaleDocDate.ToString("dd-MMM-yyyy"),
                                         SiteName = site.SiteName,
                                     };

                        return result.OrderByDescending(cc => cc.SaleDocDate).ToList();
                    }
                }
                catch (Exception ex)
                { string errorMsg = ex.Message; return new List<TenderDetailModel>(); }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<TenderDetailModel>(); }
        }
        #endregion



        #region [Get GST Report]
        /// <summary>
        /// Data Provider - Get GST Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<GSTReportModel> GetGSTReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<GSTReportModel>();

                // This code will get GST Mothly Report
                if (reportType == ReportTypeEnum.GSTMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<GSTReportModel>(reportType, siteCode, "", fromDate, toDate);
                    result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                    return result;
                }

                // This code will get GST Daily Report
                result = ExecuteCommonReportProcedure<GSTReportModel>(ReportTypeEnum.GSTDailyReport, siteCode, "", fromDate, toDate);
                result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<GSTReportModel>(); }
        }
        #endregion

        #region [Get Skip Sale Report]
        /// <summary>
        /// Data Provider - Get Skip Sale Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<SkipSaleReportModel> GetSkipSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<SkipSaleReportModel>();

                // This code will get Skip Sale Mothly Report
                if (reportType == ReportTypeEnum.SkipSaleMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<SkipSaleReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }

                // This code will get Skip Sale Daily Report
                result = ExecuteCommonReportProcedure<SkipSaleReportModel>(ReportTypeEnum.SkipSaleDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SkipSaleReportModel>(); }
        }
        #endregion

        #region [Get Skip Sale Report]
        /// <summary>
        /// Data Provider - Get Skip Sale Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<UberSaleReportModel> GetUberSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<UberSaleReportModel>();

                // This code will get Uber Sale Mothly Report
                if (reportType == ReportTypeEnum.UberSaleMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<UberSaleReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }

                // This code will get Uber Sale Daily Report
                result = ExecuteCommonReportProcedure<UberSaleReportModel>(ReportTypeEnum.UberSaleDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<UberSaleReportModel>(); }
        }
        #endregion
        #region [Get Doordash Sale Report]
        /// <summary>
        /// Get Doordash Sale Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<DoordashSaleReportModel> GetDoordashSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<DoordashSaleReportModel>();

                // This code will get Doordash Sale Mothly Report
                if (reportType == ReportTypeEnum.DoordashSaleMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<DoordashSaleReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }

                // This code will get Doordash Sale Daily Report
                result = ExecuteCommonReportProcedure<DoordashSaleReportModel>(ReportTypeEnum.DoordashSaleDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<DoordashSaleReportModel>(); }
        }
        #endregion
        #region [Get Sales Comparison Report]
        /// <summary>
        /// Get Sales Comparison Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<SalesComparisonReportModel> GetSalesComparisonReport(int month, int year, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                if (month > 0)
                {
                    fromDate = new DateTime(year, month, 1);
                    toDate = new DateTime(year, month, 31);
                }
                else
                {
                    fromDate = new DateTime(year, 1, 1);
                    toDate = new DateTime(year, 12, 31);
                }

                var result = new List<SalesComparisonReportModel>();
                result = ExecuteCommonReportProcedure<SalesComparisonReportModel>(ReportTypeEnum.SalesComparisonReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SalesComparisonReportModel>(); }
        }
        #endregion

        #region [Get Company Report]
        /// <summary>
        /// Get Company Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="companyName"></param>
        /// <returns></returns>
        public List<CompanyReportModel> GetCompanyReport(string siteCode, string companyName)
        {
            try
            {

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@CompanyName",Value=companyName}
                    };

                var _proc = @"sp_GetCompanyReport @SiteCode,@CompanyName";
                return ExecuteSQLQueryToList<CompanyReportModel>(_proc, sqlparams);
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CompanyReportModel>(); }
        }
        #endregion

        #region [Get Departmentwise Sales Comparison Report]
        /// <summary>
        /// Get Departmentwise Sales Comparison Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<DepartmentWiseSalesComparisonReportModel> GetDepartmentwiseSalesComparisonReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<DepartmentWiseSalesComparisonReportModel>();
                result = ExecuteCommonReportProcedure<DepartmentWiseSalesComparisonReportModel>(ReportTypeEnum.DepartmentWiseSalesComparisonReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<DepartmentWiseSalesComparisonReportModel>(); }
        }
        #endregion

        public List<GSTPayableReportModel> GetGSTPayableReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<GSTPayableReportModel>();

                // This code will get GST Mothly Report
                if (reportType == ReportTypeEnum.GSTPayableMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<GSTPayableReportModel>(reportType, siteCode, "", fromDate, toDate);
                    //result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                    return result;
                }

                // This code will get GST Quaterly Report
                result = ExecuteCommonReportProcedure<GSTPayableReportModel>(ReportTypeEnum.GSTPayableQuaterlyReport, siteCode, "", fromDate, toDate);
                //result.ForEach(cc => cc.TotalGSTBalance = cc.TotalGSTReceived - cc.TotalGSTPaid);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<GSTPayableReportModel>(); }
        }



        #region [Get Timesheet Report]
        /// <summary>
        /// Get Timesheet Report
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="empId"></param>
        /// <returns></returns>
        public TimesheetReportModel GetTimesheetReport(int companyId, string siteCode,
                                int year = 0, int month = 0, string empId = "")
        {
            try
            {

                DateTime fromDate = new DateTime(year, month, 1);
                int lastDay = DateTime.DaysInMonth(fromDate.Date.Year, fromDate.Date.Month);
                DateTime toDate = new DateTime(fromDate.Year, fromDate.Month, lastDay);
                int workingHours = 0;

                var result = new TimesheetReportModel();
                var timesheetEmployee = new TimesheetEmployeeModel();
                var timesheetDetail = new TimesheetDetailReportModel();

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@CompanyId",Value=companyId},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };

                var _proc = @"sp_GetTimesheetReport @SiteCode,@CompanyId, @EmployeeId, @FromDate, @ToDate";
                var queryResult = ExecuteSQLQueryToList<TimesheetReportModel>(_proc, sqlparams);
                queryResult.ForEach(cc => cc.StrDate = cc.Date.ToString());


                if (queryResult.Count > 0)
                {
                    Int64 maxRowRank = queryResult.Max(cc => cc.RowRank);
                    int numberOfDaysInMonth = DateTime.DaysInMonth(queryResult[0].Date.Year, queryResult[0].Date.Month);
                    // Get All Employees
                    for (int i = 1; i <= maxRowRank; i++)
                    {
                        timesheetEmployee = new TimesheetEmployeeModel();

                        timesheetEmployee.EmployeeName = queryResult.Where(cc => cc.RowRank == i).Select(cc => cc.EmployeeName).FirstOrDefault();
                        timesheetEmployee.RowRank = queryResult.Where(cc => cc.RowRank == i).Select(cc => cc.RowRank).FirstOrDefault();
                        result.NumOfDaysInMonth = numberOfDaysInMonth;
                        result.EmployeeList.Add(timesheetEmployee);
                    }

                    for (int j = 1; j <= numberOfDaysInMonth; j++)
                    {
                        workingHours = 0;
                        for (int e = 1; e <= maxRowRank; e++)
                        {
                            timesheetDetail = new TimesheetDetailReportModel();
                            timesheetDetail.Date = new DateTime(year, month, j);
                            timesheetDetail.StrDate = timesheetDetail.Date.ToString("dd-MMM-yy");
                            timesheetDetail.Day = timesheetDetail.Date.DayOfWeek.ToString();
                            timesheetDetail.BusinessHours = queryResult[0].BusinessHours;

                            bool doBlankEntry = false;
                            timesheetEmployee = new TimesheetEmployeeModel();
                            var specificDateList = queryResult.Where(cc => cc.Date == timesheetDetail.Date).ToList();
                            if (specificDateList.Count > 0)
                            {
                                var employeeTimeSheet = specificDateList.Where(cc => cc.RowRank == e).FirstOrDefault();
                                if (employeeTimeSheet != null)
                                {
                                    timesheetDetail.Timings = employeeTimeSheet.Timings;
                                    timesheetDetail.Hours = employeeTimeSheet.Hours;
                                    workingHours = workingHours + employeeTimeSheet.Hours;
                                    timesheetDetail.StrHours = employeeTimeSheet.Hours.ToString();
                                    timesheetDetail.SiteCode = employeeTimeSheet.SiteCode;
                                    timesheetDetail.Remark = employeeTimeSheet.Remark;
                                    timesheetDetail.CompanyName = employeeTimeSheet.CompanyName;
                                    timesheetDetail.OpeningTime = employeeTimeSheet.OpeningTime;
                                    timesheetDetail.ClosingTime = employeeTimeSheet.ClosingTime;
                                    timesheetDetail.RowRank = e;
                                    timesheetDetail.RowDateRank = j;
                                }
                                else doBlankEntry = true;
                            }
                            else doBlankEntry = true;

                            if (doBlankEntry)
                            {
                                timesheetDetail.Timings = "Off";
                                timesheetDetail.Hours = 0;
                                timesheetDetail.HoursDifference = 0;
                                timesheetDetail.StrHours = String.Empty;
                                timesheetDetail.Remark = String.Empty;
                                timesheetDetail.RowDateRank = j;
                                timesheetDetail.RowRank = e;
                                doBlankEntry = false;
                            }
                            if (workingHours > timesheetDetail.BusinessHours)
                                timesheetDetail.HoursDifference = workingHours - timesheetDetail.BusinessHours;
                            timesheetDetail.WorkingHours = workingHours;
                            result.TimesheetDetail.Add(timesheetDetail);
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new TimesheetReportModel(); }
        }
        #endregion

        #region [Get Department Sales Report]
        /// <summary>
        /// Data Provider - Get Department Sales Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<DepartmentSalesReportModel> GetDepartmentSalesReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<DepartmentSalesReportModel> lst = new List<DepartmentSalesReportModel>();

                // This code will send Electronic Settlement Mothly Report
                if (reportType == ReportTypeEnum.DepartmentSalesMonthlyReport)
                    lst = ExecuteCommonReportProcedure<DepartmentSalesReportModel>(reportType, siteCode, "", fromDate, toDate);

                // This code will send Electronic Settlement Daily Report
                if (reportType == ReportTypeEnum.DepartmentSalesDailyReport)
                    lst = ExecuteCommonReportProcedure<DepartmentSalesReportModel>(reportType, siteCode, "", fromDate, toDate);
                return lst;

            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<DepartmentSalesReportModel>(); }
        }
        #endregion
        public List<PayrollReportModel> GetPayrollReport(int payrollCompanyId, int year, int month, string CompId = "", string empId = "")
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@PayrollCompanyId",Value=payrollCompanyId},
                          new SqlParameter {ParameterName="@Year",Value=year},
                          new SqlParameter {ParameterName="@Month",Value=month},
                          new SqlParameter {ParameterName="@SiteCode",Value=CompId},
                          new SqlParameter {ParameterName="@EmpId",Value=empId}
                    };
                var _proc = @"sp_PayrollReport @PayrollCompanyId,@Year, @Month,@SiteCode,@EmpId";
                var queryResult = ExecuteSQLQueryToList<PayrollReportModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<PayrollReportModel>(); }
        }
        public List<PayrollCompanyModel> GetCompanyForDropdown()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                try
                {
                    List<PayrollCompanyModel> lstEmployee = db.tbl_PayrollCompany
                                .Select(cc => new PayrollCompanyModel
                                {
                                    PayrollCompanyId = cc.PayrollCompanyId,
                                    PayrollCompanyName = cc.PayrollCompanyName
                                }).ToList();
                    return lstEmployee;
                }
                catch (Exception ex)
                {
                    return new List<PayrollCompanyModel>();
                }
            }
        }
        public List<SiteCommonModel> GetSiteByCompanyNameForDropdown(string companyName = "")
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                try
                {
                    List<SiteCommonModel> result = db.tbl_Site.Where(cc => cc.CompanyName == companyName || companyName == "")
                                .Select(cc => new SiteCommonModel
                                {
                                    SiteId = cc.SiteCode,
                                    SiteName = cc.SiteName
                                }).ToList();
                    return result;
                }
                catch (Exception ex)
                {
                    return new List<SiteCommonModel>();
                }
            }
        }
        public List<EmployeeModelDropdown> GetEmployeeFromClockin(int companyId, string siteCode)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@CompanyId",Value=companyId},
                          new SqlParameter {ParameterName="@ProcId",Value=2}
                    };
                var _proc = @"sp_GetCommonData @ProcId,@CompanyId, @SiteCode";
                var queryResult = ExecuteSQLQueryToList<EmployeeModelDropdown>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<EmployeeModelDropdown>(); }
        }
        public List<SiteCommonModel> GetSiteByCompanyId(int companyId = 0)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@PayrollCompanyId",Value=companyId}
                    };
                var _proc = @"usp_GetSiteByCompanyID @PayrollCompanyId";
                var queryResult = ExecuteSQLQueryToList<SiteCommonModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SiteCommonModel>(); }
        }
        public List<PhoneCardGiftCardSaleReportModel> GetPhoneCardGiftCardSaleReport(int reportType, int categorId = 0, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=reportType},
                          new SqlParameter {ParameterName="@categoryId",Value=categorId},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
              };
                var _proc = @"sp_PhoneCardGiftCardSalesReport @spTypeId,@categoryId,@SiteCode,@FromDate,@ToDate";
                var result = ExecuteSQLQueryToList<PhoneCardGiftCardSaleReportModel>(_proc, sqlparams);
                //  result.ForEach(cc => cc.StrTransactionDate = cc.TransactionDate.ToString("yyyy-MM-dd"));
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<PhoneCardGiftCardSaleReportModel>(); }
        }
        public List<EODFileModel> GetEodFileLinksByDateSurveyShift(string saleType, DateTime dt, string SiteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                DateTime date = dt.Date;
                List<EODFileModel> result = db.tbl_EODFile.Where(cc => cc.SurveyShift == saleType && cc.SiteId == SiteId &&
                EntityFunctions.TruncateTime(cc.InitDate) == EntityFunctions.TruncateTime(date))
                    .Select(cc => new EODFileModel
                    {
                        SaleLink = cc.SaleLink,
                        PhysicalName = cc.PhysicalName,
                        EODFileId = cc.EODFileID,
                    }).ToList();
                return result;
            }
        }

    }
}

