using IMSCommon;
using IMSEntityModel;
using System;
using System.Data.Objects;
using System.Linq;

namespace IMSDataProvider
{
    public class SettlementVoucherProvider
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
                    decimal generateDocNo = db.Tbl_SettlementVoucher.Count();
                    if (generateDocNo == 0) docNumber = $"{str}1";
                    else docNumber = str + (++generateDocNo);
                    return docNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Get Tender Voucher Details]
        /// <summary>
        /// Data Provider - Get Tender Voucher Details
        /// </summary>
        /// <param name="strVoucherDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public TenderDetailModel GetTenderVoucherDetails(string strVoucherDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    TenderDetailModel result = db.TenderDetails.Where(cc => cc.SiteCode == siteId
                     && cc.StrSessionDate == strVoucherDate).ToList().
                    Select(cc => new TenderDetailModel
                    {
                        //Debit = cc.Debit ?? 0M,
                        //Credit = cc.Credit ?? 0M
                    }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new TenderDetailModel();
            }

        }
        #endregion

        #region [Get Sales Doc Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Sales Doc Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public SalesDocVoucherModel GetFuelSaleDetails(DateTime voucherDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    SalesDocVoucherModel result = db.Tbl_SalesDocVoucher.Where(cc => cc.SiteId == siteId && cc.ItemCategoryID == (int)ItemCategoryEnum.Fuel
                     && EntityFunctions.TruncateTime(cc.SaleDocDate) == voucherDate).ToList().
                    Select(cc => new SalesDocVoucherModel
                    {
                        SalesDocId = cc.SalesDocID,
                        SalesDocVoucherTenderDetailModelList = cc.Tbl_SalesDocVoucherDetail.Select(dd => new SalesDocVoucherDetailModel
                        {
                            Pk_ItemId = dd.Pk_ItemId,
                            ItemName = dd.tbl_Item.Item,
                            UnitPrice = dd.UnitPrice,
                            Quantity = dd.Quantity,
                            NetAmount = dd.NetAmount,
                            CommissionRate = dd.tbl_Item.Commission,
                        }).ToList()
                    }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message;
                //return new SalesDocVoucherModel();
            }

        }
        #endregion

        #region [Get Fuel Sale Amount]
        /// <summary>
        /// Data Provider - Get Fuel Sale Amount
        /// </summary>
        /// <param name="voucherDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public decimal FuelSaleAmount(DateTime voucherDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    decimal result = db.tbl_ConsolidateFile.Where(cc => cc.SiteId == siteId && EntityFunctions.TruncateTime(cc.SaleDocDate) == voucherDate).ToList()
                    .Select(cc => cc.FuelSaleAmount ?? 0M).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return 0M;
            }

        }
        #endregion

        #region [Save Update Settlement Advice]
        /// <summary>
        /// Data Provider - Save Update Settlement Advice
        /// </summary>
        /// <param name="settlementAdviceModel"></param>
        /// <returns></returns>
        public int SaveUpdateSettlementAdvice(SettlementVoucherModel settlementAdviceModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_SettlementVoucher tblSettlementAdvice = new Tbl_SettlementVoucher();
                    Tbl_SettlementVoucherDetail tblSettlementDetail = new Tbl_SettlementVoucherDetail();
                    if (settlementAdviceModel.SettlementVoucherId > 0)
                        tblSettlementAdvice = db.Tbl_SettlementVoucher.Where(cc => cc.SettlementVoucherID == settlementAdviceModel.SettlementVoucherId).FirstOrDefault();
                    if (tblSettlementAdvice != null)
                    {
                        tblSettlementAdvice.SettlementVoucherID = settlementAdviceModel.SettlementVoucherId;
                        tblSettlementAdvice.VoucherDate = settlementAdviceModel.VoucherDate;
                        tblSettlementAdvice.VoucherNo = settlementAdviceModel.VoucherNo;
                        tblSettlementAdvice.StrVoucherDate = settlementAdviceModel.StrVoucherDate;
                        tblSettlementAdvice.SiteID = settlementAdviceModel.SiteId;
                        tblSettlementAdvice.IsSubmitted = settlementAdviceModel.IsSubmitted;
                        tblSettlementAdvice.InitiatorComment = settlementAdviceModel.InitiatorComment;
                        tblSettlementAdvice.App1 = settlementAdviceModel.App1;
                        tblSettlementAdvice.App2 = settlementAdviceModel.App2;
                        tblSettlementAdvice.Status = settlementAdviceModel.Status;
                        tblSettlementAdvice.UpdatedDate = DateTime.Now;
                        //tblSettlementAdvice.FileUrl = settlementAdviceModel.FileUrl;
                        if (settlementAdviceModel.SettlementVoucherId == 0)
                        {
                            tblSettlementAdvice.CreatedBy = settlementAdviceModel.CreatedBy;
                            tblSettlementAdvice.CreatedDate = DateTime.Now;
                            db.Tbl_SettlementVoucher.AddObject(tblSettlementAdvice);
                        }

                        var settlementList = db.Tbl_SettlementVoucherDetail.Where(cc => cc.SettlementVoucherID == settlementAdviceModel.SettlementVoucherId).ToList();
                        foreach (var delItem in settlementList)
                        {
                            db.Tbl_SettlementVoucherDetail.DeleteObject(delItem);
                            db.SaveChanges();
                        }
                        //var settlement = db.Tbl_SettlementVoucher.Where(cc => cc.SettlementVoucherID == settlementAdviceModel.SettlementVoucherId).ToList();
                        //foreach (var delItem in settlement)
                        //{
                        //    db.Tbl_SettlementVoucher.DeleteObject(delItem);
                        //    db.SaveChanges();
                        //}

                        foreach (var item in settlementAdviceModel.SettlementVoucherDetailModelList)
                        {
                            tblSettlementDetail = new Tbl_SettlementVoucherDetail();
                            tblSettlementDetail.SettlementVoucherID = settlementAdviceModel.SettlementVoucherId;
                            tblSettlementAdvice.VoucherDate = settlementAdviceModel.VoucherDate;
                            tblSettlementDetail.DailyStoreRentIncludingGST = item.DailyStoreRentIncludingGST;
                            tblSettlementDetail.StrDate = item.StrDate;
                            tblSettlementDetail.GSTPaidOnRent = item.GSTPaidOnRent;
                            tblSettlementDetail.NetRent = item.NetRent;
                            tblSettlementDetail.ActualCommision = item.ActualCommision;
                            tblSettlementDetail.FuelComExcludingGST = item.FuelComExcludingGST;
                            tblSettlementDetail.RecGSTOnFuel = item.RecGSTOnFuel;
                            tblSettlementDetail.TotalFuelCommission = item.TotalFuelCommission;
                            tblSettlementDetail.CommisionDiff = item.CommisionDiff;
                            tblSettlementDetail.CardsReimbursement = item.CardsReimbursement;
                            tblSettlementDetail.Debit = item.Debit;
                            tblSettlementDetail.Credit = item.Credit;
                            tblSettlementDetail.TotalCrDr = item.TotalCrDr;
                            tblSettlementDetail.DiffCrDr = item.DiffCrDr;
                            tblSettlementDetail.ActualSettlement = item.ActualSettlement;
                            tblSettlementDetail.TotalSettlement = item.TotalSettlement;
                            tblSettlementDetail.FinalSettlement = item.FinalSettlement;
                            tblSettlementDetail.DiffSettlements = item.DiffSettlements;
                            tblSettlementDetail.FairShare = item.FairShare;
                            tblSettlementDetail.OtherCharges = item.OtherCharges;
                            tblSettlementDetail.FoodOtherCredits = item.FoodOtherCredits;
                            db.Tbl_SettlementVoucherDetail.AddObject(tblSettlementDetail);

                        }
                    }
                    db.SaveChanges();
                    return settlementAdviceModel.SettlementVoucherId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully
                                                                          : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        #region [Get Settlement Voucher Id]
        /// <summary>
        /// Data Provider: Get Settlement Voucher Id
        /// </summary>
        /// <param name="siteId"></param>
        /// <param name="strVoucherDate"></param>
        /// <returns></returns>
        public decimal GetSettlementVoucherId(string siteId, string strVoucherDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal settlementVoucherId = db.Tbl_SettlementVoucher.Where(cc => cc.StrVoucherDate == strVoucherDate && cc.SiteID == siteId)
                    .Select(cc => cc.SettlementVoucherID).FirstOrDefault();
                return settlementVoucherId;
            }
        }
        #endregion

        public SettlementVoucherModel GetSettlementRecord(decimal settlementId, string Sitecode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                SettlementVoucherModel result = db.Tbl_SettlementVoucher.Where(cc => cc.SettlementVoucherID == settlementId && cc.SiteID == Sitecode).ToList()
                    .Select(cc => new SettlementVoucherModel
                    {
                        VoucherNo = cc.VoucherNo,
                        VoucherDate = cc.VoucherDate,
                        SiteId = cc.SiteID,
                        StrVoucherDate = cc.StrVoucherDate,
                        CreatedBy = cc.CreatedBy,
                        InitiatorComment = cc.InitiatorComment,
                        IsSubmitted = cc.IsSubmitted,
                        SettlementVoucherDetailModelList = cc.Tbl_SettlementVoucherDetail.Where(dd => dd.SettlementVoucherID == settlementId).ToList()
                        .Select(dd => new SettlementVoucherDetailModel
                        {
                            StrDate = dd.StrDate,
                            DailyStoreRentIncludingGST = dd.DailyStoreRentIncludingGST,
                            GSTPaidOnRent = dd.GSTPaidOnRent,
                            NetRent = dd.NetRent,
                            ActualCommision = dd.ActualCommision,
                            FuelComExcludingGST = dd.FuelComExcludingGST,
                            RecGSTOnFuel = dd.RecGSTOnFuel,
                            TotalFuelCommission = dd.TotalFuelCommission,
                            CommisionDiff = dd.CommisionDiff,
                            CardsReimbursement = dd.CardsReimbursement,
                            Debit = dd.Debit,
                            Credit = dd.Credit,
                            TotalCrDr = dd.TotalCrDr,
                            DiffCrDr = dd.DiffCrDr,
                            ActualSettlement = dd.ActualSettlement,
                            TotalSettlement = dd.TotalSettlement,
                            FinalSettlement = dd.FinalSettlement,
                            DiffSettlements = dd.DiffSettlements,
                            FairShare = dd.FairShare,
                            OtherCharges = dd.OtherCharges,
                            FoodOtherCredits = dd.FoodOtherCredits,
                            SettlementVoucherDetailID = dd.SettlementVoucherDetailID
                        }).OrderByDescending(dd => dd.StrDate).ToList()
                    }).FirstOrDefault();
                return result;
            }
        }
        public SettlementVoucherModel GetAllSettlementRecord(DateTime VoucherDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                SettlementVoucherModel result = db.Tbl_SettlementVoucher.Where(cc => cc.VoucherDate <= VoucherDate && cc.SiteID == SiteCode).ToList()
                    .Select(cc => new SettlementVoucherModel
                    {
                        VoucherNo = cc.VoucherNo,
                        VoucherDate = cc.VoucherDate,
                        SiteId = cc.SiteID,
                        StrVoucherDate = cc.StrVoucherDate,
                        CreatedBy = cc.CreatedBy,
                        InitiatorComment = cc.InitiatorComment,
                        IsSubmitted = cc.IsSubmitted,
                        SettlementVoucherDetailModelList = cc.Tbl_SettlementVoucherDetail.Where(dd => dd.SettlementVoucherID == cc.SettlementVoucherID).ToList()
                        .Select(dd => new SettlementVoucherDetailModel
                        {
                            StrDate = dd.StrDate,
                            DailyStoreRentIncludingGST = dd.DailyStoreRentIncludingGST,
                            GSTPaidOnRent = dd.GSTPaidOnRent,
                            NetRent = dd.NetRent,
                            ActualCommision = dd.ActualCommision,
                            FuelComExcludingGST = dd.FuelComExcludingGST,
                            RecGSTOnFuel = dd.RecGSTOnFuel,
                            TotalFuelCommission = dd.TotalFuelCommission,
                            CommisionDiff = dd.CommisionDiff,
                            CardsReimbursement = dd.CardsReimbursement,
                            Debit = dd.Debit,
                            Credit = dd.Credit,
                            TotalCrDr = dd.TotalCrDr,
                            DiffCrDr = dd.DiffCrDr,
                            ActualSettlement = dd.ActualSettlement,
                            TotalSettlement = dd.TotalSettlement,
                            FinalSettlement = dd.FinalSettlement,
                            DiffSettlements = dd.DiffSettlements,
                            FairShare = dd.FairShare,
                            OtherCharges = dd.OtherCharges,
                            FoodOtherCredits = dd.FoodOtherCredits
                        }).ToList()
                    }).FirstOrDefault();
                return result;
            }
        }
    }
}
