using IMSCommon;
using IMSEntityModel;
using System;
using System.Data.Objects;
using System.Linq;

namespace IMSDataProvider
{
    public class CSStoreProvider
    {
        public string GenerateDocumentNoBySiteId(string str)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string documentNumber = string.Empty;
                    decimal generateDocNo = db.tbl_CStore.Count();
                    if (generateDocNo == 0) documentNumber = $"{str}1";
                    else documentNumber = str + (++generateDocNo);
                    return documentNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        public int SaveUpdateConsolidateFileForDEO(CSStoreModel consolidateModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_CStore consolidateFile = new tbl_CStore();
                    //Tbl_SalesDocVoucher salesDocVoucher = new Tbl_SalesDocVoucher();
                    tbl_ConsolidateFile tblConsolidateFile = new tbl_ConsolidateFile();

                    tbl_CStore objtbl_CStore = new tbl_CStore();
                    objtbl_CStore = db.tbl_CStore.Where(cc => cc.SiteId == objtbl_CStore.SiteId && cc.SaleDocDate == objtbl_CStore.SaleDocDate).FirstOrDefault();
                    if (objtbl_CStore != null)
                    {
                        consolidateModel.CSStoreId = objtbl_CStore.CSStoreID;
                    }

                    tblConsolidateFile = db.tbl_ConsolidateFile.Where(cc => cc.SaleDate == consolidateModel.SaleDate).FirstOrDefault();
                    if (tblConsolidateFile != null)
                    {
                        tblConsolidateFile.Status = 3;
                        db.SaveChanges();
                    }
                    // List<SalesDocVoucherModel> saleDocVoucherList = new List<SalesDocVoucherModel>();
                    if (consolidateModel.CSStoreId > 0) consolidateFile = db.tbl_CStore.Where(cc => cc.CSStoreID == consolidateModel.CSStoreId).FirstOrDefault();
                    if (consolidateFile != null)
                    {
                        consolidateFile.SaleDocId = consolidateModel.SaleDocId;
                        consolidateFile.SaleDate = consolidateModel.SaleDate;
                        consolidateFile.SaleDocDate = consolidateModel.SaleDocDate;
                        consolidateFile.TotalMerchantdiser = consolidateModel.TotalMerchantdiser;
                        consolidateFile.TotalFuelSale = consolidateModel.TotalFuelSale;
                        consolidateFile.MilkSale = consolidateModel.MilkSale;
                        consolidateFile.TobaccoSale = consolidateModel.TobaccoSale;
                        consolidateFile.LottoSale = consolidateModel.LottoSale;
                        consolidateFile.OverShort = consolidateModel.OverShort;
                        consolidateFile.WWF = consolidateModel.WWF;
                        consolidateFile.OtherSale = consolidateModel.OtherSale;
                        consolidateFile.TotalAllCategory = consolidateModel.TotalAllCategory;
                        consolidateFile.CStoreSale = consolidateModel.CStoreSale;
                        consolidateFile.MerchntdiseSale = consolidateModel.MerchntdiseSale;
                        consolidateFile.FuelSale = consolidateModel.FuelSale;
                        consolidateFile.Discounts = consolidateModel.Discounts;
                        consolidateFile.Tax = consolidateModel.Tax;
                        consolidateFile.ContainerDeposits = consolidateModel.ContainerDeposits;
                        consolidateFile.AirMilesCash = consolidateModel.AirMilesCash;
                        consolidateFile.AirMilesCollector = consolidateModel.AirMilesCollector;
                        consolidateFile.Cash = consolidateModel.Cash;
                        consolidateFile.Credit = consolidateModel.Credit;
                        consolidateFile.Debit = consolidateModel.Debit;
                        consolidateFile.LotteryWinner = consolidateModel.LotteryWinner;
                        consolidateFile.AirMilesCashPO = consolidateModel.AirMilesCashPO;
                        consolidateFile.AirMilesCollectorPO = consolidateModel.AirMilesCollectorPO;
                        consolidateFile.CashPO = consolidateModel.CashPO;
                        consolidateFile.CreditPO = consolidateModel.CreditPO;
                        consolidateFile.DebitPO = consolidateModel.DebitPO;
                        consolidateFile.LotteryWinnerPO = consolidateModel.LotteryWinnerPO;
                        consolidateFile.CategorySale = consolidateModel.CategorySale;
                        consolidateFile.DifferenceSale = consolidateModel.DifferenceSale;
                        consolidateFile.InitiateBy = consolidateModel.InitiateBy;
                        consolidateFile.InitiateDate = consolidateModel.InitiateDate;
                        consolidateFile.InitiateComment = consolidateModel.InitiateComment;
                        consolidateFile.App1 = consolidateModel.App1;
                        if (consolidateModel.App1Date != DateTime.MinValue)
                            consolidateFile.App1Date = consolidateModel.App1Date;
                        consolidateFile.App1Comment = consolidateModel.App1Comment;
                        consolidateFile.App2 = consolidateModel.App2;
                        if (consolidateModel.App2Date != DateTime.MinValue)
                            consolidateFile.App2Date = consolidateModel.App2Date;
                        consolidateFile.App2Comment = consolidateModel.App2Comment;
                        consolidateFile.App3 = consolidateModel.App3;
                        if (consolidateModel.App3Date != DateTime.MinValue)
                            consolidateFile.App3Date = consolidateModel.App3Date;
                        consolidateFile.App3Comment = consolidateModel.App3Comment;
                        consolidateFile.App4 = consolidateModel.App4;
                        if (consolidateModel.App4Date != DateTime.MinValue)
                            consolidateFile.App4Date = consolidateModel.App4Date;
                        consolidateFile.App4Comment = consolidateModel.App4Comment;
                        consolidateFile.App5 = consolidateModel.App5;
                        if (consolidateModel.App5Date != DateTime.MinValue)
                            consolidateFile.App5Date = consolidateModel.App5Date;
                        consolidateFile.App5Comment = consolidateModel.App5Comment;
                        consolidateFile.PrintComment = consolidateModel.PrintComment;
                        if (consolidateModel.PrintDate != DateTime.MinValue)
                            consolidateFile.PrintDate = consolidateModel.PrintDate;
                        consolidateFile.CompId = consolidateModel.CompId;
                        consolidateFile.SiteId = consolidateModel.SiteId;
                        consolidateFile.Status = consolidateModel.Status;
                        if (consolidateModel.CSStoreId == 0)
                        {
                            consolidateFile.InitiateBy = consolidateModel.InitiateBy;
                            consolidateFile.InitiateDate = consolidateModel.InitiateDate;
                            db.tbl_CStore.AddObject(consolidateFile);
                        }
                        db.SaveChanges();
                    }
                    return consolidateModel.CSStoreId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }

        public decimal GetCStoreId(DateTime saleDocDate, string Sitecode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_CStore.Where(cc => EntityFunctions.TruncateTime(cc.SaleDocDate) == saleDocDate && cc.SiteId == Sitecode)
                    .Select(cc => cc.CSStoreID).FirstOrDefault();
                return id;
            }
        }
        public CSStoreModel GetCStoreDetails(decimal cStoreId, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                CSStoreModel result = db.tbl_CStore.Where(cc => cc.CSStoreID == cStoreId && cc.SiteId == SiteCode)
                    .Select(cc => new CSStoreModel
                    {
                        SaleDocId = cc.SaleDocId,
                        SaleDate = cc.SaleDate,
                        SaleDocDate = cc.SaleDocDate,
                        TotalMerchantdiser = cc.TotalMerchantdiser ?? 0M,
                        TotalFuelSale = cc.TotalFuelSale ?? 0M,
                        MilkSale = cc.MilkSale ?? 0M,
                        TobaccoSale = cc.TobaccoSale ?? 0M,
                        LottoSale = cc.LottoSale ?? 0M,
                        WWF = cc.WWF ?? 0M,
                        OtherSale = cc.OtherSale ?? 0M,
                        TotalAllCategory = cc.TotalAllCategory ?? 0M,
                        CStoreSale = cc.CStoreSale ?? 0M,
                        MerchntdiseSale = cc.MerchntdiseSale ?? 0M,
                        FuelSale = cc.FuelSale ?? 0M,
                        Discounts = cc.Discounts ?? 0M,
                        Tax = cc.Tax ?? 0M,
                        ContainerDeposits = cc.ContainerDeposits ?? 0M,
                        AirMilesCash = cc.AirMilesCash ?? 0M,
                        AirMilesCollector = cc.AirMilesCollector ?? 0M,
                        Cash = cc.Cash ?? 0M,
                        Credit = cc.Credit ?? 0M,
                        Debit = cc.Debit ?? 0M,
                        LotteryWinner = cc.LotteryWinner ?? 0,
                        AirMilesCashPO = cc.AirMilesCashPO ?? 0M,
                        AirMilesCollectorPO = cc.AirMilesCollectorPO ?? 0M,
                        CashPO = cc.CashPO ?? 0M,
                        CreditPO = cc.CreditPO ?? 0M,
                        DebitPO = cc.DebitPO ?? 0M,
                        LotteryWinnerPO = cc.LotteryWinnerPO ?? 0M,
                        CategorySale = cc.CategorySale ?? 0M,
                        DifferenceSale = cc.DifferenceSale ?? 0M,
                        InitiateBy = cc.InitiateBy,
                        InitiateDate = cc.InitiateDate ?? default(DateTime),
                        InitiateComment = cc.InitiateComment,
                        App1 = cc.App1,
                        App1Date = cc.App1Date ?? default(DateTime),
                        App1Comment = cc.App1Comment,
                        App2 = cc.App2,
                        App2Date = cc.App2Date ?? default(DateTime),
                        App2Comment = cc.App2Comment,
                        App3 = cc.App3,
                        App3Date = cc.App3Date ?? default(DateTime),
                        App3Comment = cc.App3Comment,
                        App4 = cc.App4,
                        App4Date = cc.App4Date ?? default(DateTime),
                        App4Comment = cc.App4Comment,
                        App5 = cc.App5,
                        App5Date = cc.App5Date ?? default(DateTime),
                        App5Comment = cc.App5Comment,
                        PrintComment = cc.PrintComment,
                        CompId = cc.CompId,
                        SiteId = cc.SiteId,
                        Status = cc.Status,
                        OverShort = cc.OverShort ?? 0M,
                    }).FirstOrDefault();
                return result;
            }
        }

        public decimal GetSaleDocId(DateTime saleDocDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.Tbl_SalesDocVoucher.Where(cc => EntityFunctions.TruncateTime(cc.SaleDocDate) == saleDocDate
                && cc.ItemCategoryID == 5)
                    .Select(cc => cc.SalesDocID).FirstOrDefault();
                return id;
            }
        }

        #region [Get Tender Detail By Date]
        /// <summary>
        /// Data Provider : Get Tender Detail By Date
        /// </summary>
        /// <param name="strSessionDate"></param>
        /// <returns></returns>
        public TenderDetailModel GetTenderDetailByDate(string strSessionDate, string Sitecode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailModel tenderDetail = db.TenderDetails.Where(cc => cc.StrSessionDate == strSessionDate && cc.SiteCode == Sitecode)
               .Select(cc => new TenderDetailModel
               {
                   TenderId = cc.TenderID,
                   TenderDocNo = cc.TenderDocNo,
                   StrSessionDate = cc.StrSessionDate,
                   SaleDocDate = cc.SaleDocDate,
                   CStoreSale = cc.CStoreSale ?? 0M,
                   TobaccoSale = cc.TobaccoSale ?? 0M,
                   OnlineLottoSale = cc.OnlineLottoSale ?? 0M,
                   ScratchandWin = cc.ScratchandWin ?? 0M,
                   //MilkSale = cc.MilkSale ?? 0M,
                   //WWFSale = cc.WWFSale ?? 0M,
                   //PhoneCardSale = cc.PhoneCardSale ?? 0M,
                   //GiftCardSale = cc.GiftCardSale ?? 0M,
                   //ActivationFee = cc.ActivationFee ?? 0M,
                   //OtherSale = cc.OtherSale ?? 0M,
                   //TotalOfCategoriesSale = cc.TotalOfCategoriesSale ?? 0M,
                   //DifferenceOfCategory = cc.DifferenceOfCategory ?? 0M,
                   //MerchandiseSale = cc.MerchandiseSale ?? 0M,
                   //FuelSale = cc.FuelSale ?? 0M,
                   //Tax = cc.Tax ?? 0M,
                   //ContainerDeposit = cc.ContainerDeposit ?? 0M,
                   //Discount = cc.Discount ?? 0M,
                   //TotalOfSaleandTax = cc.TotalOfSaleandTax ?? 0M,
                   //AirmileCash = cc.AirnileCash ?? 0M,
                   //AirmileCollector = cc.AirmileCollector ?? 0M,
                   //Debit = cc.Debit ?? 0M,
                   //Credit = cc.Credit ?? 0M,
                   //LotteryWinner = cc.LotteryWinner ?? 0M,
                   //Cash = cc.Cash ?? 0M,
                   //UberEats = cc.UberEats ?? 0M,
                   //Payout = cc.Payout ?? 0M,
                   //SafeDrop = cc.SafeDrop ?? 0M,
                   //TotalOfTender = cc.TotalOfTender ?? 0M,
                   //DEOComment = cc.DEOComment,
                   //InitiateBy = cc.InitiateBy,
                   //Shortage = cc.Shortage ?? 0M,
               }).FirstOrDefault();
                return tenderDetail;
            }
        }
        #endregion

    }
}
