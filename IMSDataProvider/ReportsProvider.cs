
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
                                                                    && EntityFunctions.TruncateTime(cc.CreatedDate) >= startDate
                                                                    && EntityFunctions.TruncateTime(cc.CreatedDate) <= endDate)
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
                        reportRow.Particulars = db.tbl_Item.Where(cc => cc.Pk_ItemId == inventoryTransaction.Pk_ItemId && cc.IsDeleted == false).Select(cc => cc.Item).FirstOrDefault();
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
                List<CStoreReportModel> lstResult = new List<CStoreReportModel>();
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    // This code will send CStore Monthly Report
                    if (reportType == ReportTypeEnum.CStoreMonthlyReport)
                        lstResult = ExecuteCommonReportProcedure<CStoreReportModel>(reportType, siteCode, "", fromDate, toDate);


                    // This code will send CStore Daily Report
                    if (reportType == ReportTypeEnum.CStoreDailyReport)
                        lstResult = ExecuteCommonReportProcedure<CStoreReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return lstResult;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CStoreReportModel>(); }
        }
        #endregion

        #region [Get GST Collected and Paid Report]
        public List<GSTCollectedPaidReportModel> GetGSTCollectedPaidReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<string> siteCodes = ParseGstReportSiteCodes(db, siteCode);
                    var siteResults = new List<GSTCollectedPaidReportModel>();

                    foreach (string code in siteCodes)
                    {
                        string siteName = db.tbl_Site.Where(s => s.SiteCode == code).Select(s => s.SiteName).FirstOrDefault() ?? code;

                        if (reportType == ReportTypeEnum.GSTCollectedPaidMonthlyReport && fromDate.HasValue && toDate.HasValue)
                        {
                            var cursor = new DateTime(fromDate.Value.Year, fromDate.Value.Month, 1);
                            var end = new DateTime(toDate.Value.Year, toDate.Value.Month, 1);

                            while (cursor <= end)
                            {
                                var monthStart = cursor;
                                var monthEnd = new DateTime(cursor.Year, cursor.Month, DateTime.DaysInMonth(cursor.Year, cursor.Month));
                                if (monthStart < fromDate.Value) monthStart = fromDate.Value;
                                if (monthEnd > toDate.Value) monthEnd = toDate.Value;

                                siteResults.Add(BuildGstCollectedPaidSummary(db, code, siteName, monthStart, monthEnd, true));
                                cursor = cursor.AddMonths(1);
                            }
                        }
                        else
                        {
                            DateTime start = fromDate ?? DateTime.Today;
                            DateTime endDate = toDate ?? DateTime.Today;
                            siteResults.Add(BuildGstCollectedPaidSummary(db, code, siteName, start, endDate, false));
                        }
                    }

                    if (siteCodes.Count <= 1)
                        return siteResults;

                    var consolidatedResults = new List<GSTCollectedPaidReportModel>();
                    bool isMonthly = reportType == ReportTypeEnum.GSTCollectedPaidMonthlyReport;

                    if (isMonthly)
                    {
                        foreach (var periodGroup in siteResults
                            .GroupBy(r => new { r.YearNumber, r.MonthNumber, r.MonthName, r.StrFromDate, r.StrToDate, r.StrDate })
                            .OrderBy(g => g.Key.YearNumber).ThenBy(g => g.Key.MonthNumber))
                        {
                            consolidatedResults.Add(BuildConsolidatedGstSummary(periodGroup.ToList(), true));
                        }
                    }
                    else
                    {
                        consolidatedResults.Add(BuildConsolidatedGstSummary(siteResults, false));
                    }

                    return consolidatedResults.Concat(siteResults).ToList();
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<GSTCollectedPaidReportModel>();
            }
        }

        private static List<string> ParseGstReportSiteCodes(RetailERPEntitiesPark db, string siteCode)
        {
            if (!string.IsNullOrWhiteSpace(siteCode))
            {
                return siteCode.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .ToList();
            }

            return db.tbl_Site
                .OrderBy(s => s.SiteName)
                .Select(s => s.SiteCode)
                .Where(c => c != null && c != "")
                .ToList();
        }

        private static GSTCollectedPaidReportModel BuildConsolidatedGstSummary(List<GSTCollectedPaidReportModel> siteItems, bool isMonthly)
        {
            var first = siteItems.First();
            decimal salesGstCollected = siteItems.Sum(x => x.SalesGstCollected);
            decimal pdiGstCollectedReceived = siteItems.Sum(x => x.PdiGstCollectedReceived);
            decimal otherGstReceived = siteItems.Sum(x => x.OtherGstReceived);
            decimal invoiceGstPaid = siteItems.Sum(x => x.InvoiceGstPaid);
            decimal pdiGstPaid = siteItems.Sum(x => x.PdiGstPaid);
            decimal otherGstPaid = siteItems.Sum(x => x.OtherGstPaid);
            decimal totalSales = siteItems.Sum(x => x.TotalSales);
            decimal totalInvoiceAmount = siteItems.Sum(x => x.TotalInvoiceAmount);
            decimal totalGstReceived = salesGstCollected + pdiGstCollectedReceived + otherGstReceived;
            decimal totalGstPaid = invoiceGstPaid + pdiGstPaid + otherGstPaid;

            return new GSTCollectedPaidReportModel
            {
                IsConsolidated = true,
                SiteCode = "",
                SiteName = "Consolidated",
                StrFromDate = first.StrFromDate,
                StrToDate = first.StrToDate,
                StrDate = first.StrDate,
                YearNumber = first.YearNumber,
                MonthNumber = first.MonthNumber,
                MonthName = isMonthly ? first.MonthName : string.Empty,
                SalesGstCollected = salesGstCollected,
                PdiGstCollectedReceived = pdiGstCollectedReceived,
                OtherGstReceived = otherGstReceived,
                TotalGstReceived = totalGstReceived,
                InvoiceGstPaid = invoiceGstPaid,
                PdiGstPaid = pdiGstPaid,
                OtherGstPaid = otherGstPaid,
                TotalGstPaid = totalGstPaid,
                TotalGstPayable = totalGstReceived - totalGstPaid,
                TotalSales = totalSales,
                TotalInvoiceAmount = totalInvoiceAmount
            };
        }

        private GSTCollectedPaidReportModel BuildGstCollectedPaidSummary(
            RetailERPEntitiesPark db,
            string siteCode,
            string siteName,
            DateTime fromDate,
            DateTime toDate,
            bool isMonthly)
        {
            DateTime rangeStart = fromDate.Date;
            DateTime rangeEnd = toDate.Date;

            decimal salesGstCollected = db.tbl_CStorPark
                .Where(c => (c.SiteId == siteCode)
                    && c.SaleDocDate >= rangeStart && c.SaleDocDate <= rangeEnd)
                .ToList()
                .Sum(c => c.GSTCollected ?? 0M);

            var pdiRows = db.TenderDetailsParks
                .Where(p => (p.SiteCode == siteCode)
                    && p.SaleDocDate >= rangeStart && p.SaleDocDate <= rangeEnd)
                .ToList();

            var tenderRows = db.TenderDetails
               .Where(p => (p.SiteCode == siteCode)
                   && p.SaleDocDate >= rangeStart && p.SaleDocDate <= rangeEnd)
               .ToList();


            decimal pdiGstCollectedReceived = pdiRows.Sum(p =>
                 (p.TotalGstPaidOnRentableSales ?? 0M));

            decimal TotalSale = tenderRows.Sum(p =>
                 (p.CStoreSale ?? 0M));
            if (salesGstCollected == 0)
            {
                 salesGstCollected = tenderRows.Sum(p =>
                    (p.GSTCollected ?? 0M));
            }

            decimal pdiGstPaid = pdiRows.Sum(p => p.GrandTotalGSTPaid ?? 0M);
            decimal otherGstReceived = 0;
            
            decimal invoiceGstPaid = 0M;
            decimal invoiceAmount = 0M;
            try
            {
                // Match Invoice Report (Invoice.aspx): only invoices that have a matching
                // Purchase/Invoice EOD file and valid vendor/payment mode.
                const string invoiceReportFilterSql = @"
                  FROM dbo.tbl_Invoice t1
                  INNER JOIN dbo.tbl_Vendor t2 ON t2.VendorID = t1.VendorID
                  INNER JOIN dbo.ModeOfPayment t3 ON t3.ModeOfPaymentID = t2.MOPID
                  INNER JOIN dbo.tbl_EODFile e				  
					ON
					(
						t1.EODFileID = CAST(e.EODFileID AS VARCHAR(50))
						OR t1.EODFileID = e.FileGroupNumber
					)
					AND t1.SiteId = e.SiteId
                  WHERE e.SaleType = 'Purchase/Invoice'
                    AND t1.SiteId = {0}
                    AND CONVERT(DATE, t1.InvoiceDate) >= {1}
                    AND CONVERT(DATE, t1.InvoiceDate) <= {2}";

                invoiceGstPaid = db.ExecuteStoreQuery<decimal?>(
                    @"SELECT SUM(ISNULL(t1.InvoiceGSTAmount, 0))" + invoiceReportFilterSql,
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;

                invoiceAmount = db.ExecuteStoreQuery<decimal?>(
                    @"SELECT SUM(ISNULL(t1.InvoiceAmount, 0))" + invoiceReportFilterSql,
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;
            }
            catch
            {
                //// Fallback: sum invoices by site/date only (same as previous behaviour)
                //invoiceGstPaid = db.ExecuteStoreQuery<decimal?>(
                //    @"SELECT SUM(ISNULL(InvoiceGSTAmount, 0))
                //      FROM dbo.tbl_Invoice
                //      WHERE SiteId = {0}
                //        AND CONVERT(DATE, InvoiceDate) >= {1}
                //        AND CONVERT(DATE, InvoiceDate) <= {2}",
                //    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;

                //invoiceAmount = db.ExecuteStoreQuery<decimal?>(
                //    @"SELECT SUM(ISNULL(InvoiceAmount, 0))
                //      FROM dbo.tbl_Invoice
                //      WHERE SiteId = {0}
                //        AND CONVERT(DATE, InvoiceDate) >= {1}
                //        AND CONVERT(DATE, InvoiceDate) <= {2}",
                //    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;
            }

            decimal totalGstReceived = salesGstCollected + pdiGstCollectedReceived + otherGstReceived;
            decimal totalGstPaid = invoiceGstPaid + pdiGstPaid;

            return new GSTCollectedPaidReportModel
            {
                SiteCode = siteCode,
                SiteName = siteName,
                StrFromDate = fromDate.ToString("dd-MMM-yyyy"),
                StrToDate = toDate.ToString("dd-MMM-yyyy"),
                StrDate = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy"),
                YearNumber = fromDate.Year,
                MonthNumber = fromDate.Month,
                MonthName = isMonthly
                    ? System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(fromDate.Month)
                    : string.Empty,
                SalesGstCollected = salesGstCollected,
                PdiGstCollectedReceived = pdiGstCollectedReceived,
                OtherGstReceived = otherGstReceived,
                TotalGstReceived = totalGstReceived,
                InvoiceGstPaid = invoiceGstPaid,
                PdiGstPaid = pdiGstPaid,
                OtherGstPaid = 0,
                TotalGstPaid = totalGstPaid,
                TotalGstPayable = totalGstReceived - totalGstPaid,
                TotalSales = TotalSale,
                TotalInvoiceAmount= invoiceAmount
            };
        }
        #endregion

        #region [Get PST Collected and Paid Report]
        public List<PSTCollectedPaidReportModel> GetPSTCollectedPaidReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<string> siteCodes = ParseGstReportSiteCodes(db, siteCode);
                    var siteResults = new List<PSTCollectedPaidReportModel>();

                    foreach (string code in siteCodes)
                    {
                        string siteName = db.tbl_Site.Where(s => s.SiteCode == code).Select(s => s.SiteName).FirstOrDefault() ?? code;

                        if (reportType == ReportTypeEnum.PSTCollectedPaidMonthlyReport && fromDate.HasValue && toDate.HasValue)
                        {
                            var cursor = new DateTime(fromDate.Value.Year, fromDate.Value.Month, 1);
                            var end = new DateTime(toDate.Value.Year, toDate.Value.Month, 1);

                            while (cursor <= end)
                            {
                                var monthStart = cursor;
                                var monthEnd = new DateTime(cursor.Year, cursor.Month, DateTime.DaysInMonth(cursor.Year, cursor.Month));
                                if (monthStart < fromDate.Value) monthStart = fromDate.Value;
                                if (monthEnd > toDate.Value) monthEnd = toDate.Value;

                                siteResults.Add(BuildPstCollectedPaidSummary(db, code, siteName, monthStart, monthEnd, true));
                                cursor = cursor.AddMonths(1);
                            }
                        }
                        else
                        {
                            DateTime start = fromDate ?? DateTime.Today;
                            DateTime endDate = toDate ?? DateTime.Today;
                            siteResults.Add(BuildPstCollectedPaidSummary(db, code, siteName, start, endDate, false));
                        }
                    }

                    if (siteCodes.Count <= 1)
                        return siteResults;

                    var consolidatedResults = new List<PSTCollectedPaidReportModel>();
                    bool isMonthly = reportType == ReportTypeEnum.PSTCollectedPaidMonthlyReport;

                    if (isMonthly)
                    {
                        foreach (var periodGroup in siteResults
                            .GroupBy(r => new { r.YearNumber, r.MonthNumber, r.MonthName, r.StrFromDate, r.StrToDate, r.StrDate })
                            .OrderBy(g => g.Key.YearNumber).ThenBy(g => g.Key.MonthNumber))
                        {
                            consolidatedResults.Add(BuildConsolidatedPstSummary(periodGroup.ToList(), true));
                        }
                    }
                    else
                    {
                        consolidatedResults.Add(BuildConsolidatedPstSummary(siteResults, false));
                    }

                    return consolidatedResults.Concat(siteResults).ToList();
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<PSTCollectedPaidReportModel>();
            }
        }

        private static PSTCollectedPaidReportModel BuildConsolidatedPstSummary(List<PSTCollectedPaidReportModel> siteItems, bool isMonthly)
        {
            var first = siteItems.First();
            decimal salesPstCollected = siteItems.Sum(x => x.SalesPstCollected);
            decimal pdiPstCollectedReceived = siteItems.Sum(x => x.PdiPstCollectedReceived);
            decimal otherPstReceived = siteItems.Sum(x => x.OtherPstReceived);
            decimal invoicePstPaid = siteItems.Sum(x => x.InvoicePstPaid);
            decimal pdiPstPaid = siteItems.Sum(x => x.PdiPstPaid);
            decimal otherPstPaid = siteItems.Sum(x => x.OtherPstPaid);
            decimal totalSales = siteItems.Sum(x => x.TotalSales);
            decimal totalInvoiceAmount = siteItems.Sum(x => x.TotalInvoiceAmount);
            // Report rows: (2) Sales PST Collected + (3) Other PST received. PDI is not a line on this report.
            decimal totalPstReceived = salesPstCollected + otherPstReceived;
            decimal totalPstPaid = invoicePstPaid + otherPstPaid;

            return new PSTCollectedPaidReportModel
            {
                IsConsolidated = true,
                SiteCode = "",
                SiteName = "Consolidated",
                StrFromDate = first.StrFromDate,
                StrToDate = first.StrToDate,
                StrDate = first.StrDate,
                YearNumber = first.YearNumber,
                MonthNumber = first.MonthNumber,
                MonthName = isMonthly ? first.MonthName : string.Empty,
                SalesPstCollected = salesPstCollected,
                PdiPstCollectedReceived = pdiPstCollectedReceived,
                OtherPstReceived = otherPstReceived,
                TotalPstReceived = totalPstReceived,
                InvoicePstPaid = invoicePstPaid,
                PdiPstPaid = pdiPstPaid,
                OtherPstPaid = otherPstPaid,
                TotalPstPaid = totalPstPaid,
                TotalPstPayable = totalPstReceived - totalPstPaid,
                TotalSales = totalSales,
                TotalInvoiceAmount = totalInvoiceAmount
            };
        }

        private PSTCollectedPaidReportModel BuildPstCollectedPaidSummary(
            RetailERPEntitiesPark db,
            string siteCode,
            string siteName,
            DateTime fromDate,
            DateTime toDate,
            bool isMonthly)
        {
            DateTime rangeStart = fromDate.Date;
            DateTime rangeEnd = toDate.Date;

            decimal salesPstCollected = db.TenderDetails
                .Where(c => c.SiteCode == siteCode
                    && c.SaleDocDate >= rangeStart && c.SaleDocDate <= rangeEnd)
                .ToList()
                .Sum(c => c.PSTCollected ?? 0M);

            // PDI / Tender PST collected (legacy TenderDetail when available for site)
            var tenderRows = db.TenderDetails
                .Where(p => p.SiteCode == siteCode
                    && p.SaleDocDate >= rangeStart && p.SaleDocDate <= rangeEnd)
                .ToList();

            decimal pdiPstCollectedReceived = tenderRows.Sum(p => p.PSTCollected ?? 0M);
            decimal totalSales = tenderRows.Sum(p => p.CStoreSale ?? 0M);

            decimal invoicePstPaid = 0M;
            decimal invoiceAmount = 0M;
            try
            {
                // Match Invoice Report (Invoice.aspx): only invoices that have a matching
                // Purchase/Invoice EOD file and valid vendor/payment mode.
                const string invoiceReportFilterSql = @"
                  FROM dbo.tbl_Invoice t1
                  INNER JOIN dbo.tbl_Vendor t2 ON t2.VendorID = t1.VendorID
                  INNER JOIN dbo.ModeOfPayment t3 ON t3.ModeOfPaymentID = t2.MOPID
                  INNER JOIN dbo.tbl_EODFile e
                      ON e.PhysicalName = t1.InvoiceFileName
                     AND e.siteid = t1.siteid
                     AND CONVERT(DATE, e.InitDate) = CONVERT(DATE, t1.InvoiceDate)
                  WHERE e.SaleType = 'Purchase/Invoice'
                    AND t1.SiteId = {0}
                    AND CONVERT(DATE, t1.InvoiceDate) >= {1}
                    AND CONVERT(DATE, t1.InvoiceDate) <= {2}";

                invoicePstPaid = db.ExecuteStoreQuery<decimal?>(
                    @"SELECT SUM(ISNULL(t1.InvoicePSTAmount, 0))" + invoiceReportFilterSql,
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;

                invoiceAmount = db.ExecuteStoreQuery<decimal?>(
                    @"SELECT SUM(ISNULL(t1.InvoiceTotalAmount, 0))" + invoiceReportFilterSql,
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;
            }
            catch
            {
                invoicePstPaid = db.ExecuteStoreQuery<decimal?>(
                    @"SELECT SUM(ISNULL(InvoicePSTAmount, 0))
                      FROM dbo.tbl_Invoice
                      WHERE SiteId = {0}
                        AND CONVERT(DATE, InvoiceDate) >= {1}
                        AND CONVERT(DATE, InvoiceDate) <= {2}",
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;

                invoiceAmount = db.ExecuteStoreQuery<decimal?>(
                    @"SELECT SUM(ISNULL(InvoiceTotalAmount, 0))
                      FROM dbo.tbl_Invoice
                      WHERE SiteId = {0}
                        AND CONVERT(DATE, InvoiceDate) >= {1}
                        AND CONVERT(DATE, InvoiceDate) <= {2}",
                    siteCode, rangeStart, rangeEnd).FirstOrDefault() ?? 0M;
            }

            decimal otherPstReceived = 0M;
            decimal otherPstPaid = 0M;
            // Report rows: (2) Sales PST Collected + (3) Other PST received.
            decimal totalPstReceived = salesPstCollected + otherPstReceived;
            decimal totalPstPaid = invoicePstPaid + otherPstPaid;

            return new PSTCollectedPaidReportModel
            {
                SiteCode = siteCode,
                SiteName = siteName,
                StrFromDate = fromDate.ToString("dd-MMM-yyyy"),
                StrToDate = toDate.ToString("dd-MMM-yyyy"),
                StrDate = fromDate.ToString("dd-MMM-yyyy") + " to " + toDate.ToString("dd-MMM-yyyy"),
                YearNumber = fromDate.Year,
                MonthNumber = fromDate.Month,
                MonthName = isMonthly
                    ? System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(fromDate.Month)
                    : string.Empty,
                SalesPstCollected = salesPstCollected,
                PdiPstCollectedReceived = pdiPstCollectedReceived,
                OtherPstReceived = otherPstReceived,
                TotalPstReceived = totalPstReceived,
                InvoicePstPaid = invoicePstPaid,
                PdiPstPaid = 0,
                OtherPstPaid = otherPstPaid,
                TotalPstPaid = totalPstPaid,
                TotalPstPayable = totalPstReceived - totalPstPaid,
                TotalSales = totalSales,
                TotalInvoiceAmount = invoiceAmount
            };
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
                    List<CashPayoutModel> lstResult = new List<CashPayoutModel>();
                    // This code will send Cash Settlement Mothly Report
                    if (reportType == ReportTypeEnum.CashSettlementMonthlyReport)
                        lstResult = ExecuteCommonReportProcedure<CashPayoutModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Cash Settlement Daily Report
                    if (reportType == ReportTypeEnum.CashSettlementDailyReport)
                        lstResult = ExecuteCommonReportProcedure<CashPayoutModel>(reportType, siteCode, "", fromDate, toDate);
                    return lstResult;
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
        public List<EmployeePaymentReportModel> GetEmployeePaymentReport(ReportTypeEnum reportType, string siteCode = "", string empId = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                List<EmployeePaymentReportModel> lstResult = new List<EmployeePaymentReportModel>();
                // This code will send Employee Payment Mothly Report
                if (reportType == ReportTypeEnum.EmpPayMonthlyReport)
                    lstResult = ExecuteCommonReportProcedure<EmployeePaymentReportModel>(reportType, siteCode, empId, fromDate, toDate);
                // This code will send Employee Payment Daily Report
                if (reportType == ReportTypeEnum.EmpPayDailyReport)
                    lstResult = ExecuteCommonReportProcedure<EmployeePaymentReportModel>(reportType, siteCode, empId, fromDate, toDate);

                return lstResult;
            }
            catch (Exception ex)
            {
                return new List<EmployeePaymentReportModel>();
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
                List<CarsWashModel> lstCarWash = new List<CarsWashModel>();
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    // This code will send CarWash Detailed Mothly Report
                    if (reportType == ReportTypeEnum.CarWashDetailedMonthlyReport)
                        return ExecuteCommonReportProcedure<CarsWashModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send CarWash Detailed Daily Report
                    if (reportType == ReportTypeEnum.CarWashDetailedDailyReport)
                        return ExecuteCommonReportProcedure<CarsWashModel>(reportType, siteCode, "", fromDate, toDate);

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
                List<FuelCommissionReportModel> lstReport = new List<FuelCommissionReportModel>();
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    // This code will send FC Detailed Mothly Report
                    if (reportType == ReportTypeEnum.FCMonthlyReport)
                        lstReport = ExecuteCommonReportProcedure<FuelCommissionReportModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send FC Detailed Daily Report
                    if (reportType == ReportTypeEnum.FCDailyReport)
                        lstReport = ExecuteCommonReportProcedure<FuelCommissionReportModel>(reportType, siteCode, "", fromDate, toDate);

                    return lstReport;
                }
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
        private List<T> ExecuteInventoryCommonReportProcedure<T>(ReportTypeEnum reportType, string siteCode = "", string empId = "",
                                                       DateTime? fromDate = null, DateTime? toDate = null, int ItemCategory = 0, int StockPointID = 0, int subcategory = 0,string company="0") where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate},
                          new SqlParameter {ParameterName="@ItemCategory",Value=ItemCategory},
                          new SqlParameter {ParameterName="@StockPointID",Value=StockPointID},
                          new SqlParameter {ParameterName="@SubItemCategory",Value=subcategory},
                          new SqlParameter {ParameterName="@Company",Value=company}
                    };
            var _proc = @"Get_InventoryReport @spTypeId,@SiteCode,@EmployeeId,@FromDate,@ToDate,@ItemCategory,@StockPointID,@SubItemCategory,@Company";
            int? previousTimeout = this.Database.CommandTimeout;
            this.Database.CommandTimeout = 180;
            try
            {
                return ExecuteSQLQueryToList<T>(_proc, sqlparams);
            }
            finally
            {
                this.Database.CommandTimeout = previousTimeout;
            }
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
                List<TenderDetailParkModel> lstResult = new List<TenderDetailParkModel>();
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    // This code will send Fuel Mothly Report
                    if (reportType == ReportTypeEnum.FuelMonthlyReport)
                        lstResult = ExecuteCommonReportProcedure<TenderDetailParkModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Fuel Daily Report
                    if (reportType == ReportTypeEnum.FuelDailyReport)
                        lstResult = ExecuteCommonReportProcedure<TenderDetailParkModel>(reportType, siteCode, "", fromDate, toDate);
                    return lstResult;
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
                List<CarWashModel> lstResult = new List<CarWashModel>();
                // This code will send Fuel Mothly Report
                if (reportType == ReportTypeEnum.CarWashMonthlyReport)
                    lstResult = ExecuteCommonReportProcedure<CarWashModel>(reportType, siteCode, "", fromDate, toDate);

                // This code will send Fuel Daily Report
                if (reportType == ReportTypeEnum.CarWashDailyReport)
                    lstResult = ExecuteCommonReportProcedure<CarWashModel>(reportType, siteCode, "", fromDate, toDate);
                return lstResult;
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
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
              };
                var _proc = @"sp_RentReport @spTypeId,@SiteCode,@FromDate,@ToDate";
                var result = ExecuteSQLQueryToList<RentReportModel>(_proc, sqlparams);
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
                    List<TenderDetailParkModel> lstResult = new List<TenderDetailParkModel>();
                    // This code will send Electronic Settlement Mothly Report
                    if (reportType == ReportTypeEnum.ElectronicSettlementReport)
                        lstResult = ExecuteCommonReportProcedure<TenderDetailParkModel>(reportType, siteCode, "", fromDate, toDate);

                    // This code will send Electronic Settlement Daily Report
                    if (reportType == ReportTypeEnum.ElectronicSettlementDailyReport)
                        lstResult = ExecuteCommonReportProcedure<TenderDetailParkModel>(reportType, siteCode, "", fromDate, toDate);
                    return lstResult;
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
                List<TenderDetailModel> lstResult = new List<TenderDetailModel>();
                try
                {
                    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                    {
                        // This code will send PST Mothly Report
                        if (reportType == ReportTypeEnum.PSTMonthlyReport)
                            lstResult = ExecuteCommonReportProcedure<TenderDetailModel>(reportType, siteCode, "", fromDate, toDate);

                        // This code will send PST Daily Report
                        if (reportType == ReportTypeEnum.PSTDailyReport)
                            lstResult = ExecuteCommonReportProcedure<TenderDetailModel>(reportType, siteCode, "", fromDate, toDate);
                        return lstResult;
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
        /// Hours are stored as HH.MM (e.g. 8.30 = 8 hours 30 minutes), not decimal hours.
        /// </summary>
        private static int HhMmToMinutes(decimal hhmm)
        {
            bool negative = hhmm < 0;
            hhmm = Math.Abs(hhmm);
            int hours = (int)Math.Truncate(hhmm);
            int minutes = (int)Math.Round((hhmm - hours) * 100m, MidpointRounding.AwayFromZero);
            if (minutes > 59)
                minutes = 59;
            int total = hours * 60 + minutes;
            return negative ? -total : total;
        }

        private static decimal MinutesToHhMm(int totalMinutes)
        {
            bool negative = totalMinutes < 0;
            totalMinutes = Math.Abs(totalMinutes);
            int hours = totalMinutes / 60;
            int minutes = totalMinutes % 60;
            decimal result = hours + (minutes / 100m);
            return negative ? -result : result;
        }

        private static decimal AddHhMm(decimal a, decimal b)
        {
            return MinutesToHhMm(HhMmToMinutes(a) + HhMmToMinutes(b));
        }

        private static decimal SubtractHhMm(decimal a, decimal b)
        {
            return MinutesToHhMm(HhMmToMinutes(a) - HhMmToMinutes(b));
        }

        private static string FormatHhMm(decimal hhmm)
        {
            int totalMinutes = Math.Abs(HhMmToMinutes(hhmm));
            int hours = totalMinutes / 60;
            int minutes = totalMinutes % 60;
            string value = hours + "." + minutes.ToString("00");
            return hhmm < 0 ? "-" + value : value;
        }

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
                decimal workingHours = 0;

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
                                    timesheetDetail.ShiftName = employeeTimeSheet.ShiftName;
                                    timesheetDetail.Timings = employeeTimeSheet.Timings;
                                    timesheetDetail.Hours = employeeTimeSheet.Hours;
                                    workingHours = AddHhMm(workingHours, employeeTimeSheet.Hours);
                                    timesheetDetail.StrHours = FormatHhMm(employeeTimeSheet.Hours);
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
                            if (HhMmToMinutes(workingHours) > HhMmToMinutes(timesheetDetail.BusinessHours))
                                timesheetDetail.HoursDifference = SubtractHhMm(workingHours, timesheetDetail.BusinessHours);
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
        public TimesheetReportModel GetEmpTimesheetReport(int companyId, string siteCode,
                        int year = 0, int month = 0, string empId = "")
        {
            try
            {

                DateTime fromDate = new DateTime(year, month, 1);
                int lastDay = DateTime.DaysInMonth(fromDate.Date.Year, fromDate.Date.Month);
                DateTime toDate = new DateTime(fromDate.Year, fromDate.Month, lastDay);
                decimal workingHours = 0;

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

                var _proc = @"sp_GetEmpTimesheetReport @SiteCode,@CompanyId, @EmployeeId, @FromDate, @ToDate";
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
                                    timesheetDetail.ShiftName = employeeTimeSheet.ShiftName;
                                    timesheetDetail.Timings = employeeTimeSheet.Timings;
                                    timesheetDetail.Hours = employeeTimeSheet.Hours;
                                    workingHours = AddHhMm(workingHours, employeeTimeSheet.Hours);
                                    timesheetDetail.StrHours = FormatHhMm(employeeTimeSheet.Hours);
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
                            if (HhMmToMinutes(workingHours) > HhMmToMinutes(timesheetDetail.BusinessHours))
                                timesheetDetail.HoursDifference = SubtractHhMm(workingHours, timesheetDetail.BusinessHours);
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
        public List<SiteCompanyModel> GetSiteCompanyForDropdown()
        {
            try
            {
                var _proc = @"usp_GetCompany";
                var queryResult = ExecuteSQLQueryToList<SiteCompanyModel>(_proc);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SiteCompanyModel>(); }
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
        public List<EmployeeModelDropdown> GetEmployeeFromClockin(int companyId = 0, string siteCode = "")
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@CompanyId",Value=companyId>0?companyId:0},
                          new SqlParameter {ParameterName="@ProcId",Value=2}
                    };
                var _proc = @"sp_GetCommonData @ProcId,@CompanyId, @SiteCode";
                var queryResult = ExecuteSQLQueryToList<EmployeeModelDropdown>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<EmployeeModelDropdown>(); }
        }
        public List<EmployeeModelDropdown> GetEmployeeFromClockinNew(string siteCode, int month, int year)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@Month",Value=month},
                          new SqlParameter {ParameterName="@year",Value=year}
                    };
                var _proc = @"usp_GetEmpFromAttendance @SiteCode,@Month,@year";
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
        public TimesheetReportModel GetSiteHoursReport(string siteCode,
                                int year = 0, int month = 0, string empId = "")
        {
            try
            {

                DateTime fromDate = new DateTime(year, month, 1);
                int lastDay = DateTime.DaysInMonth(fromDate.Date.Year, fromDate.Date.Month);
                DateTime toDate = new DateTime(fromDate.Year, fromDate.Month, lastDay);
                decimal workingHours = 0;

                var result = new TimesheetReportModel();
                var timesheetEmployee = new TimesheetEmployeeModel();
                var timesheetDetail = new TimesheetDetailReportModel();

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };

                var _proc = @"sp_GetSiteHoursReport @SiteCode, @EmployeeId, @FromDate, @ToDate";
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
                                    timesheetDetail.ShiftName = employeeTimeSheet.ShiftName;
                                    timesheetDetail.Timings = employeeTimeSheet.Timings;
                                    timesheetDetail.Hours = employeeTimeSheet.Hours;
                                    workingHours = AddHhMm(workingHours, employeeTimeSheet.Hours);
                                    timesheetDetail.StrHours = FormatHhMm(employeeTimeSheet.Hours);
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
                            if (HhMmToMinutes(workingHours) > HhMmToMinutes(timesheetDetail.BusinessHours))
                                timesheetDetail.HoursDifference = SubtractHhMm(workingHours, timesheetDetail.BusinessHours);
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
        #region [Get Cash Received Report]
        /// <summary>
        /// Data Provider - Get Cash Received Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<CashReceivingReportModel> GetCashReceivingReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<CashReceivingReportModel>();

                // This code will get Cash Received Monthly Report
                if (reportType == ReportTypeEnum.CashReceivedMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<CashReceivingReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }

                // This code will get Cash Received Daily Report
                result = ExecuteCommonReportProcedure<CashReceivingReportModel>(ReportTypeEnum.CashReceivedDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CashReceivingReportModel>(); }
        }
        #endregion

        #region [Get Smoke Margin Report]
        /// <summary>
        /// Data Provider - Get Smoke Margin Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<SmokeMarginReportModel> GetSmokeMarginReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<SmokeMarginReportModel>();

                // This code will get Smoke MArgin Monthly Report
                if (reportType == ReportTypeEnum.SmokeMarginMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<SmokeMarginReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }

                // This code will get Smoke MArgin Daily Report
                result = ExecuteCommonReportProcedure<SmokeMarginReportModel>(ReportTypeEnum.SmokeMarginDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SmokeMarginReportModel>(); }
        }
        #endregion

        #region [Get Inventory Report]
        /// <summary>
        /// Data Provider - Get Inventory Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<InventoryReportModel> GetInventoryReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, int ItemCategoryId = 0, int StockPointID = 0, int subcategory = 0,string company="0")
        {
            try
            {
                var result = new List<InventoryReportModel>();

                // This code will get Inventory Monthly Report
                if (reportType == ReportTypeEnum.InventoryMonthlyReport)
                {
                    result = ExecuteInventoryCommonReportProcedure<InventoryReportModel>(reportType, siteCode, "", fromDate, toDate, ItemCategoryId, StockPointID, subcategory, company);
                    return result;
                }
                //Inventory Yearly Report
                else if (reportType == ReportTypeEnum.InventoryYearlyReport)
                {
                    result = ExecuteInventoryCommonReportProcedure<InventoryReportModel>(reportType, siteCode, "", fromDate, toDate, ItemCategoryId, StockPointID, subcategory, company);
                    return result;
                }
                else
                    // This code will get Inventory Daily Report
                    result = ExecuteInventoryCommonReportProcedure<InventoryReportModel>(ReportTypeEnum.InventoryDailyReport, siteCode, "", fromDate, toDate, ItemCategoryId, StockPointID, subcategory, company);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<InventoryReportModel>(); }
        }
        #endregion

        #region [Get USD Receive Report]
        /// <summary>
        /// Data Provider -Get USD Receive Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<USDReceiveReportModel> GetUSDReceiveReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<USDReceiveReportModel>();
                // This code will get USD Receive Monthly Report
                if (reportType == ReportTypeEnum.USDMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<USDReceiveReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }
                // This code will get USD Receive Daily Report
                result = ExecuteCommonReportProcedure<USDReceiveReportModel>(ReportTypeEnum.USDDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<USDReceiveReportModel>(); }
        }
        #endregion

        #region [Get Loan Account Report]
        /// <summary>
        /// Data Provider -Get Loan Account Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public List<LoanAccountReportModel> GetLoanAccountReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<LoanAccountReportModel>();
                // This code will get Loan Account Report Model
                if (reportType == ReportTypeEnum.LoanAccountMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<LoanAccountReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }
                // This code will get Loan Account Daily Report
                result = ExecuteCommonReportProcedure<LoanAccountReportModel>(ReportTypeEnum.LoanAccountDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<LoanAccountReportModel>(); }
        }
        #endregion
        public List<BankReceiveReportModel> GetBankReceiveReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<BankReceiveReportModel>();
                // This code will get USD Receive Monthly Report
                if (reportType == ReportTypeEnum.BankDropMonthlyReport)
                {
                    result = ExecuteCommonReportProcedure<BankReceiveReportModel>(reportType, siteCode, "", fromDate, toDate);
                    return result;
                }
                // This code will get USD Receive Daily Report
                result = ExecuteCommonReportProcedure<BankReceiveReportModel>(ReportTypeEnum.BankDropDailyReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<BankReceiveReportModel>(); }
        }
        public List<BankRecReportModel> GetBankCashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0, string OpeningBalance = "0")
        {
            try
            {
                var result = new List<BankRecReportModel>();
                result = ExecuteBankCashReportProcedure<BankRecReportModel>(ReportTypeEnum.BankCashReport, siteCode, "", fromDate, toDate, id, OpeningBalance);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<BankRecReportModel>(); }
        }
        private List<T> ExecuteBankCashReportProcedure<T>(ReportTypeEnum reportType, string siteCode = "", string empId = "",
                                               DateTime? fromDate = null, DateTime? toDate = null, int id = 0, string OpeningBalance = "0") where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate},
                          new SqlParameter {ParameterName="@id",Value=id},
                          new SqlParameter{ ParameterName="@OpeningBalance",Value=OpeningBalance}
                    };
            string[] allowedSiteCodes = { "40116", "40127", "40145", "40133" };

            if (allowedSiteCodes.Contains(siteCode))
            {
                // For specific SiteCodes
                var _proc = @"sp_BankCashReportwithoutbanlbal 
                      @spTypeId,@SiteCode,@EmployeeId,
                      @FromDate,@ToDate,@id,@OpeningBalance";

                return ExecuteSQLQueryToList<T>(_proc, sqlparams);
            }
            else
            {
                // For all other SiteCodes
                var _proc = @"sp_BankCashReport
                      @spTypeId,@SiteCode,@EmployeeId,
                      @FromDate,@ToDate,@id,@OpeningBalance";

                return ExecuteSQLQueryToList<T>(_proc, sqlparams);
            }
        }
        public List<PnlReport> GetSitePnLReport(string siteCode, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var sqlparams = new SqlParameter[]
                {
                    new SqlParameter("@SiteCode", SqlDbType.VarChar, 100) { Value = (object)siteCode ?? DBNull.Value },
                    new SqlParameter("@Year", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@Month", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@FromDate", SqlDbType.Date) { Value = fromDate.Date },
                    new SqlParameter("@ToDate", SqlDbType.Date) { Value = toDate.Date }
                };

                string _proc = "EXEC GetPnLReportData @SiteCode, @Year, @Month, @FromDate, @ToDate";

                var result = ExecuteSQLQueryToList<PnlReport>(_proc, sqlparams);
                return result ?? new List<PnlReport>();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<CreditCardRecReportModel> GetPendingCreditCardRecReport(string CrCardNm, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<CreditCardRecReportModel>();
                result = ExecuteCommonReportProcedure<CreditCardRecReportModel>(ReportTypeEnum.PendingCreditCardRecReport, CrCardNm, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCardRecReportModel>(); }
        }
        public List<CreditCardRecReportModel> GetCreditCardRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<CreditCardRecReportModel>();
                result = ExecuteCommonReportProcedure<CreditCardRecReportModel>(ReportTypeEnum.CreditCardRecReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCardRecReportModel>(); }
        }
        public List<BankRecReportModel> GetBankRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<BankRecReportModel>();
                result = ExecuteCommonReportProcedure<BankRecReportModel>(ReportTypeEnum.BankCashReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<BankRecReportModel>(); }
        }
        public List<AccountModel> GetAccountDropdown(string siteCode)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode}
                    };
                var _proc = @"sp_GetAllAccountOpeningList @SiteCode";
                var queryResult = ExecuteSQLQueryToList<AccountModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<AccountModel>(); }
        }
        public List<BankRecReportModel> GetPendingBankRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var result = new List<BankRecReportModel>();
                result = ExecuteCommonReportProcedure<BankRecReportModel>(ReportTypeEnum.PendingBankRecReport, siteCode, "", fromDate, toDate);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<BankRecReportModel>(); }
        }
        public List<SiteCommonModel> GetSiteByEmployeeAttendance(int companyId = 0, int year = 0, int month = 0)
        {
            try
            {

                DateTime fromDate = new DateTime(Convert.ToInt32(year), Convert.ToInt32(month), 1);
                int lastDay = DateTime.DaysInMonth(fromDate.Date.Year, fromDate.Date.Month);
                DateTime toDate = new DateTime(fromDate.Year, fromDate.Month, lastDay);

                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@PayrollCompanyId",Value=companyId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate}
                    };
                var _proc = @"usp_GetSiteByCompanyIDWithAtte @PayrollCompanyId,@FromDate,@ToDate";
                var queryResult = ExecuteSQLQueryToList<SiteCommonModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<SiteCommonModel>(); }
        }

        public List<AccountModel> GetCreditCardDropdown(string siteCode)
        {
            try
            {
                var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@SiteCode",Value=siteCode}
                    };
                var _proc = @"usp_GetCreditCardList @SiteCode";
                var queryResult = ExecuteSQLQueryToList<AccountModel>(_proc, sqlparams);
                return queryResult;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<AccountModel>(); }
        }

        public List<CreditCardReportModel> GetCredirCardReport(ReportTypeEnum reportType, string CrCardNm = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0, string OpeningBalance = "0")
        {
            try
            {
                var result = new List<CreditCardReportModel>();
                result = ExecuteCreditCardReportProcedure<CreditCardReportModel>(ReportTypeEnum.CreditCardReport, CrCardNm, "", fromDate, toDate, id, OpeningBalance);
                return result;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<CreditCardReportModel>(); }
        }
        private List<T> ExecuteCreditCardReportProcedure<T>(ReportTypeEnum reportType, string CrCardNm = "", string empId = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0, string OpeningBalance = "0") where T : class
        {
            var sqlparams = new SqlParameter[]{
                          new SqlParameter {ParameterName="@spTypeId",Value=(int)reportType},
                          new SqlParameter {ParameterName="@CrCardNm",Value=CrCardNm},
                          new SqlParameter {ParameterName="@EmployeeId",Value=empId},
                          new SqlParameter {ParameterName="@FromDate",Value=fromDate},
                          new SqlParameter {ParameterName="@ToDate",Value=toDate},
                          new SqlParameter {ParameterName="@id",Value=id },
                          new SqlParameter {ParameterName="@OpeningBalance",Value=OpeningBalance}
                    };
            var _proc = @"sp_CreditCardReport @spTypeId,@CrCardNm,@EmployeeId,@FromDate,@ToDate,@id,@OpeningBalance";
            return ExecuteSQLQueryToList<T>(_proc, sqlparams);
        }
    }
}

