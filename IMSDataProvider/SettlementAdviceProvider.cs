using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;

namespace IMSDataProvider
{
    public class SettlementAdviceProvider
    {
        #region [Generate Reciept No By SiteId]
        /// <summary>
        /// Data Provider - Generate Reciept No By SiteId
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GenerateDocNoBySiteId(string str)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string docNumber = string.Empty;
                    decimal generateDocNo = db.tbl_SettlementAdvice.Count();
                    if (generateDocNo == 0) docNumber = $"{str}1";
                    else docNumber = str + (++generateDocNo);
                    return docNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Save Update Settlement Advice]
        /// <summary>
        /// Data Provider - Save Update Settlement Advice
        /// </summary>
        /// <param name="settlementAdviceModel"></param>
        /// <returns></returns>
        public int SaveUpdateSettlementAdvice(SettlementAdviceModel settlementAdviceModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_SettlementAdvice tblSettlementAdvice = new tbl_SettlementAdvice();
                    if (settlementAdviceModel.SettleAdviceId > 0)
                        tblSettlementAdvice = db.tbl_SettlementAdvice.Where(cc => cc.SettleAdviceID == settlementAdviceModel.SettleAdviceId).FirstOrDefault();
                    if (tblSettlementAdvice != null)
                    {
                        tblSettlementAdvice.SettlementId = settlementAdviceModel.SettlementId;
                        tblSettlementAdvice.SettlementDate = settlementAdviceModel.SettlementDate;
                        tblSettlementAdvice.DailyStoreRentIncludingGst = settlementAdviceModel.DailyStoreRentIncludingGst;
                        tblSettlementAdvice.ActualCommission = settlementAdviceModel.ActualCommission;
                        tblSettlementAdvice.CardsReimbursements = settlementAdviceModel.CardsReimbursements;
                        tblSettlementAdvice.ActualSettlement = settlementAdviceModel.ActualSettlement;
                        tblSettlementAdvice.FairShare = settlementAdviceModel.FairShare;
                        tblSettlementAdvice.InitiateBy = settlementAdviceModel.InitiateBy;
                        tblSettlementAdvice.InitiateComment = settlementAdviceModel.InitiateComment;
                        tblSettlementAdvice.App1 = settlementAdviceModel.App1;
                        tblSettlementAdvice.App1Comment = settlementAdviceModel.App1Comment;
                        if (settlementAdviceModel.App1Date != DateTime.MinValue)
                            tblSettlementAdvice.App1Date = settlementAdviceModel.App1Date;
                        tblSettlementAdvice.App2 = settlementAdviceModel.App2;
                        tblSettlementAdvice.App2Comment = settlementAdviceModel.App2Comment;
                        if (settlementAdviceModel.App2Date != DateTime.MinValue)
                            tblSettlementAdvice.App2Date = settlementAdviceModel.App2Date;
                        tblSettlementAdvice.App3 = settlementAdviceModel.App3;
                        tblSettlementAdvice.App3Comment = settlementAdviceModel.App3Comment;
                        if (settlementAdviceModel.App3Date != DateTime.MinValue)
                            tblSettlementAdvice.App3Date = settlementAdviceModel.App3Date;
                        tblSettlementAdvice.App4 = settlementAdviceModel.App4;
                        tblSettlementAdvice.App4Comment = settlementAdviceModel.App4Comment;
                        if (settlementAdviceModel.App4Date != DateTime.MinValue)
                            tblSettlementAdvice.App4Date = settlementAdviceModel.App4Date;
                        tblSettlementAdvice.App5 = settlementAdviceModel.App5;
                        tblSettlementAdvice.App5Comment = settlementAdviceModel.App5Comment;
                        if (settlementAdviceModel.App5Date != DateTime.MinValue)
                            tblSettlementAdvice.App5Date = settlementAdviceModel.App5Date;
                        tblSettlementAdvice.PrintComment = settlementAdviceModel.PrintComment;
                        if (settlementAdviceModel.PrintDate != DateTime.MinValue)
                            tblSettlementAdvice.PrintDate = settlementAdviceModel.PrintDate;
                        tblSettlementAdvice.Status = settlementAdviceModel.Status;
                        tblSettlementAdvice.Site = settlementAdviceModel.Site;
                        tblSettlementAdvice.Debit = settlementAdviceModel.Debit;
                        tblSettlementAdvice.Credit = settlementAdviceModel.Credit;
                        tblSettlementAdvice.AirMiles = settlementAdviceModel.AirMiles;
                        tblSettlementAdvice.TotalCrDr = settlementAdviceModel.TotalCrDr;
                        tblSettlementAdvice.TotalSettlement = settlementAdviceModel.TotalSettlement;
                        tblSettlementAdvice.CompId = settlementAdviceModel.CompId;
                        tblSettlementAdvice.SiteId = settlementAdviceModel.SiteId;

                        if (settlementAdviceModel.SettleAdviceId == 0)
                        {
                            tblSettlementAdvice.InitiateDate = DateTime.Now;
                            db.tbl_SettlementAdvice.AddObject(tblSettlementAdvice);
                        }
                    }
                    db.SaveChanges();
                    return settlementAdviceModel.SettleAdviceId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully
                                                                          : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        #region [Get Sales Doc Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Sales Doc Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        //public List<SalesDocVoucherModel> GetTenderVoucherDetails(DateTime startDate, DateTime endDate, string siteId)
        //{
        //    try
        //    {
        //        using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //        {
        //            List<SalesDocVoucherModel> result = db.Tbl_SalesDocVoucher.Where(cc => cc.SiteId == siteId && cc.ItemCategoryID == 5
        //             && EntityFunctions.TruncateTime(cc.SaleDocDate) >= startDate && EntityFunctions.TruncateTime(cc.SaleDocDate) <= endDate).ToList().
        //            Select(cc => new SalesDocVoucherModel
        //            {
        //                SalesDocId = cc.SalesDocID,
        //                SalesDocVoucherTenderDetailModelList = cc.Tbl_SalesDocVoucherDetail.Select(dd => new SalesDocVoucherDetailModel
        //                {
        //                    Pk_ItemId = dd.Pk_ItemId,
        //                    UnitPrice = dd.UnitPrice,
        //                    Quantity = dd.Quantity,
        //                    NetAmount = dd.NetAmount,
        //                    VendorPayout = dd.VendorPayout,
        //                    LotteryPayout = dd.LotteryPayout,
        //                    SafeDrop = dd.SafeDrop,
        //                }).ToList()
        //            }).ToList();
        //            return result;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string errorMsg = ex.Message;
        //        return new List<SalesDocVoucherModel>();
        //    }

        //}
        #endregion

        #region [Get SettlementAdviceId]
        /// <summary>
        /// Data Provider: Get SettlementAdviceId
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public decimal GetSettlementAdviceId(DateTime startDate, DateTime endDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    decimal id = db.tbl_SettlementAdvice.Where(cc => cc.SiteId == siteId
                           && EntityFunctions.TruncateTime(cc.SettlementDate) >= startDate && EntityFunctions.TruncateTime(cc.SettlementDate) <= endDate).ToList().
                         Select(cc => cc.SettleAdviceID).FirstOrDefault();
                    return id;
                }
            }
            catch (Exception)
            {
                decimal id = 0M;
                return id;
            }
        }
        #endregion

        #region [Get Settlement Advice Detail By Id]
        /// <summary>
        /// Data Provider: Get Settlement Advice Detail By Id
        /// </summary>
        /// <param name="settlementId"></param>
        /// <returns></returns>
        public SettlementAdviceModel GetSettlementAdviceDetailById(decimal settlementId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    SettlementAdviceModel result = db.tbl_SettlementAdvice.Where(cc => cc.SettleAdviceID == settlementId).ToList().
                         Select(cc => new SettlementAdviceModel
                         {
                             SettleAdviceId = cc.SettleAdviceID,
                             SettlementId = cc.SettlementId,
                             SettlementDate = cc.SettlementDate,
                             ActualSettlement = cc.ActualSettlement ?? 0M,
                             TotalSettlement = cc.TotalSettlement ?? 0M,
                             DailyStoreRentIncludingGst = cc.DailyStoreRentIncludingGst ?? 0M,
                             CardsReimbursements = cc.CardsReimbursements ?? 0M,
                             FairShare = cc.FairShare ?? 0M,
                             Credit = cc.Credit ?? 0M,
                             Debit = cc.Debit ?? 0M,
                             TotalCrDr = cc.TotalCrDr ?? 0M,
                             ActualCommission = cc.ActualCommission ?? 0M,
                             AirMiles = cc.AirMiles ?? 0M,
                             CompId = cc.CompId,
                             Site = cc.Site,
                             SiteId = cc.SiteId,
                             Status = cc.Status ?? 0,
                             StrStatus = cc.Status == 0 ? "Can Save or Update Record" : (cc.Status == 1 ? "Pending At Audit" : "Completed"),
                             InitiateBy = cc.InitiateBy,
                             InitiateDate = cc.InitiateDate,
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
                         }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception)
            {
                return new SettlementAdviceModel();
            }
        }
        #endregion

        #region [Get All Settlement Advice Detail]
        /// <summary>
        /// Data Provider: GetAllSettlementAdviceDetail
        /// </summary>
        /// <param name="settlementId"></param>
        /// <returns></returns>
        public SettlementAdviceModel GetAllSettlementAdviceDetail()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    SettlementAdviceModel result = db.tbl_SettlementAdvice.
                         Select(cc => new SettlementAdviceModel
                         {
                             SettleAdviceId = cc.SettleAdviceID,
                             SettlementId = cc.SettlementId,
                             SettlementDate = cc.SettlementDate,
                             ActualSettlement = cc.ActualSettlement ?? 0M,
                             TotalSettlement = cc.TotalSettlement ?? 0M,
                             DailyStoreRentIncludingGst = cc.DailyStoreRentIncludingGst ?? 0M,
                             CardsReimbursements = cc.CardsReimbursements ?? 0M,
                             FairShare = cc.FairShare ?? 0M,
                             Credit = cc.Credit ?? 0M,
                             Debit = cc.Debit ?? 0M,
                             TotalCrDr = cc.TotalCrDr ?? 0M,
                             ActualCommission = cc.ActualCommission ?? 0M,
                             AirMiles = cc.AirMiles ?? 0M,
                             CompId = cc.CompId,
                             Site = cc.Site,
                             SiteId = cc.SiteId,
                             Status = cc.Status ?? 0,
                             StrStatus = cc.Status == 0 ? "Can Save or Update Record" : (cc.Status == 1 ? "Pending At Audit" : "Completed"),
                             InitiateBy = cc.InitiateBy,
                             InitiateDate = cc.InitiateDate,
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
                         }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception)
            {
                return new SettlementAdviceModel();
            }
        }
        #endregion
    }
}
