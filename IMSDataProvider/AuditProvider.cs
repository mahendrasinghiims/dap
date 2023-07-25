using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSDataProvider
{
    public class AuditProvider
    {

        #region [Get Consolidate Record Date or SiteId]
        /// <summary>
        /// Data Provider- Get Consolidate Record Date or SiteId
        /// </summary>
        /// <param name="date"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public ConsolidateModel GetConsolidateRecordDateorSiteId(string date, string siteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                ConsolidateModel result = db.tbl_ConsolidateFile.Where(cc => cc.SiteId == siteId && cc.SaleDate == date)
                    .Select(cc => new ConsolidateModel
                    {
                        ConsolidateFileId = cc.ConsolidateFileID,
                        CompId = cc.CompId,
                        SiteId = cc.SiteId,
                        SaleDocId = cc.SaleDocId,
                        SaleDate = cc.SaleDate,
                        EODReconsolidation = cc.EODReconsolidation,
                        FuelSale = cc.FuelSale,
                        TobaccoSale = cc.TobaccoSale,
                        LottoSale = cc.LottoSale,
                        MilkSale = cc.MilkSale,
                        WWFSale = cc.WWFSale,
                        GiftSale = cc.GiftSale,
                        PhoneSale = cc.PhoneSale,
                        PurchaseSale = cc.PurchaseSale,
                        BankSale = cc.BankSale,
                        MiscSale = cc.MiscSale,
                        VendorPayout = cc.VendorPayout ?? 0M,
                        LottoPayout = cc.LottoPayout ?? 0M,
                        CashPaid = cc.CashPaid ?? 0M,
                        CashReceived = cc.CashReceipt ?? 0M,
                        AvailBankDrop = cc.AvailBankDrop ?? 0M,
                        ActualBankDrop = cc.ActualBankDrop ?? 0M,
                        CashPayoutFromDrawer = cc.CashPayoutFromDrawer ?? 0M,
                        InitiateBy = cc.InitiateBy,
                        InitiateDate = cc.InitiateDate ?? default(DateTime),
                        InitiateComment = cc.InitiateComment,
                        App1 = cc.App1,
                        App2 = cc.App2,
                        App3 = cc.App3,
                        App4 = cc.App4,
                        App5 = cc.App5,
                        App1Date = cc.App1Date ?? default(DateTime),
                        App2Date = cc.App2Date ?? default(DateTime),
                        App3Date = cc.App3Date ?? default(DateTime),
                        App4Date = cc.App4Date ?? default(DateTime),
                        App5Date = cc.App5Date ?? default(DateTime),
                        App1Comment = cc.App1Comment,
                        App2Comment = cc.App2Comment,
                        App3Comment = cc.App3Comment,
                        App4Comment = cc.App4Comment,
                        App5Comment = cc.App5Comment,
                        PrintComment = cc.PrintComment,
                        PrintDate = cc.PrintDate ?? default(DateTime),
                        Status = cc.Status,
                        StorePurchasePO = cc.StorePurchasePO ?? 0M,
                        ThirdPartyEmpPO = cc.ThirdPartyEmpPO ?? 0M,
                        MgtPO = cc.MgtPO ?? 0M,
                        FuelSaleAmount = cc.FuelSaleAmount ?? 0M,
                        MerchandiseAmount = cc.MerchandiseAmount ?? 0M,
                        CashShortAddedChange = cc.CashShortAddedChange ?? 0M,
                        GiftCertificateUSDollar = cc.GiftCertificateUSDollar ?? 0M,
                    }).FirstOrDefault();
                return result;
            }
        }
        #endregion

        #region [Get Eod Cash Payout Id]
        /// <summary>
        /// Data Provider- Get Eod Cash Payout Id
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public decimal GetEodCashPayoutId(DateTime sessionEntryDate, string siteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_EODCashOut.Where(cc => cc.TransactionDocDate == sessionEntryDate && cc.SiteId == siteId).ToList()
                    .Select(cc => cc.EODCashpayoutID).FirstOrDefault();
                return id;
            }
        }
        #endregion

        #region [Get Eod Bank Drop Id]
        /// <summary>
        /// Data Provider : Get Eod Bank Drop Id
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public decimal GetEodBankDropId(DateTime sessionEntryDate, string siteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_EODBankDrop.Where(cc => cc.SaleDocDate == sessionEntryDate && cc.SiteId == siteId).Select(cc => cc.BankDropID).FirstOrDefault();
                return id;
            }
        }
        #endregion

        #region [Get status By Cash Payout Id]
        /// <summary>
        /// Data Provider- Get status By Cash Payout Id
        /// </summary>
        /// <param name="cashpayoutId"></param>
        /// <returns></returns>
        public bool GetStatusByCashPayoutId(decimal cashpayoutId, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                bool status = db.tbl_EODCashOut.Where(cc => cc.EODCashpayoutID == cashpayoutId && cc.IsApproved == true && cc.SiteId == SiteCode).Select(cc => cc.IsApproved).FirstOrDefault();
                return status;
            }
        }
        #endregion

        #region [Get status By Bankdrop Id]
        /// <summary>
        /// Data Provider- Get status By Bankdrop Id
        /// </summary>
        /// <param name="bankdropId"></param>
        /// <returns></returns>
        public bool GetStatusByBankdropId(decimal bankdropId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                bool status = db.tbl_EODBankDrop.Where(cc => cc.BankDropID == bankdropId).Select(cc => cc.IsApproved).FirstOrDefault();
                return status;
            }
        }
        #endregion
    }
}
