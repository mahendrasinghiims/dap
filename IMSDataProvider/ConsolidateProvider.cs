using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;

namespace IMSDataProvider
{
    public class ConsolidateProvider
    {
        #region [Generate DocumentNo By SiteId]
        /// <summary>
        /// Data Provider: Generate DocumentNo By SiteId
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GenerateDocumentNoBySiteId(string str)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string documentNumber = string.Empty;
                    decimal generateDocNo = db.tbl_ConsolidateFile.Count();
                    if (generateDocNo == 0) documentNumber = $"{str}1";
                    else documentNumber = str + (++generateDocNo);
                    return documentNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Get CashPayout For GridById]
        /// <summary>
        /// Data Provider- Get CashPayout For GridById
        /// </summary>
        /// <param name="eodCashPayoutId"></param>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public CashPayoutModel GetCashPayoutForGridById(decimal eodCashPayoutId, string loginId, DateTime sessionEntryDate, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    CashPayoutModel result = db.tbl_EODCashOut.Where(cc => cc.EODCashpayoutID == eodCashPayoutId && cc.InitiateBy == loginId
                    && cc.TransactionDocDate == sessionEntryDate && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new CashPayoutModel
                        {
                            EODCashpayoutId = cc.EODCashpayoutID,
                            CashPayOutFromTill = cc.CashPayOutFromTill ?? 0M,
                            GrandTotalCashPaid = cc.GrandTotalCashPaid ?? 0M,
                            CashPaidToManagement = cc.CashPaidToManagement ?? 0M,
                            CashPaidToEmployee = cc.CashPaidToEmployee ?? 0M,
                            CashLottoPayOutFromTill = cc.CashLottoPayOutFromTill ?? 0M,
                            CashPaidToStorePurchase = cc.CashPaidToStorePurchase ?? 0M,
                            AvailableCashToDepositInBank = cc.AvailableCashToDepositInBank ?? 0M,
                            CashRecieved = cc.CashRecieved,
                            GiftCertificateUSDollar = cc.GiftCertificateUSDollar ?? 0M,
                            CashShortAddedChange = cc.CashShortAddedChange ?? 0M,
                            CashPayoutFromDrawer = cc.CashPayoutFromDrawer ?? 0M
                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new CashPayoutModel();
            }
        }
        #endregion

        #region [Get Bank Drop Details]
        /// <summary>
        /// Data Provide : Get Bank Drop Details
        /// </summary>
        /// <param name="bankDropId"></param>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public BankDropModel GetBankDropDetails(decimal bankDropId, string loginId, DateTime sessionEntryDate, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    BankDropModel result = db.tbl_EODBankDrop.Where(cc => cc.BankDropID == bankDropId && cc.InitiateBy == loginId
                    && cc.SaleDocDate == sessionEntryDate && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new BankDropModel
                        {
                            BankDropId = cc.BankDropID,
                            CashPaidToEmp = cc.CashPaidToEmp ?? 0M,
                            ActualBankDropAmount = cc.ActualBankDropAmount ?? 0M,
                            ChequeDetailList = cc.tbl_EODBankDropDetailA.Select(ii => new BankDropDetailModel
                            {
                                BankDropChequeDetailId = ii.BankDropChequeDetailID,
                                ChequeAmount = ii.ChequeAmt,
                            }).ToList(),
                            CashDetailList = cc.tbl_EODBankDropDetailB.Select(cd => new BankDropDetailModel
                            {
                                CashCAD = cd.CashCAD ?? 0M,
                                CashUSD = cd.CashUSD ?? 0M,
                            }).ToList(),
                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new BankDropModel();
            }
        }
        #endregion

        #region [Save Update Consolidate File]
        /// <summary>
        /// Data Provider: Save Update Consolidate File
        /// </summary>
        /// <param name="consolidateModel"></param>
        /// <returns></returns>
        public int SaveUpdateConsolidateFile(ConsolidateModel consolidateModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_ConsolidateFile consolidateFile = new tbl_ConsolidateFile();
                    if (consolidateModel.ConsolidateFileId > 0) consolidateFile = db.tbl_ConsolidateFile.Where(cc => cc.ConsolidateFileID == consolidateModel.ConsolidateFileId).FirstOrDefault();
                    if (consolidateFile != null)
                    {
                        consolidateFile.CompId = consolidateModel.CompId;
                        consolidateFile.SiteId = consolidateModel.SiteId;
                        consolidateFile.SaleDocId = consolidateModel.SaleDocId;
                        consolidateFile.SaleDate = consolidateModel.SaleDate;
                        consolidateFile.SaleDocDate = consolidateModel.SaleDocDate;
                        consolidateFile.EODReconsolidation = consolidateModel.EODReconsolidation;
                        consolidateFile.FuelSale = consolidateModel.FuelSale;
                        consolidateFile.TobaccoSale = consolidateModel.TobaccoSale;
                        consolidateFile.LottoSale = consolidateModel.LottoSale;
                        consolidateFile.MilkSale = consolidateModel.MilkSale;
                        consolidateFile.WWFSale = consolidateModel.WWFSale;
                        consolidateFile.GiftSale = consolidateModel.GiftSale;
                        consolidateFile.PhoneSale = consolidateModel.PhoneSale;
                        consolidateFile.PurchaseSale = consolidateModel.PurchaseSale;
                        consolidateFile.BankSale = consolidateModel.BankSale;
                        consolidateFile.MiscSale = consolidateModel.MiscSale;
                        consolidateFile.VendorPayout = consolidateModel.VendorPayout;
                        consolidateFile.LottoPayout = consolidateModel.LottoPayout;
                        consolidateFile.CashPaid = consolidateModel.CashPaid;
                        consolidateFile.CashReceipt = consolidateModel.CashReceived;
                        consolidateFile.AvailBankDrop = consolidateModel.AvailBankDrop;
                        consolidateFile.ActualBankDrop = consolidateModel.ActualBankDrop;
                        consolidateFile.GiftCertificateUSDollar = consolidateModel.GiftCertificateUSDollar;
                        consolidateFile.CashShortAddedChange = consolidateModel.CashShortAddedChange;
                        consolidateFile.CashPayoutFromDrawer = consolidateModel.CashPayoutFromDrawer;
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
                        consolidateFile.Status = consolidateModel.Status;
                        if (consolidateModel.PrintDate != DateTime.MinValue)
                            consolidateFile.PrintDate = consolidateModel.PrintDate;
                        consolidateFile.CompId = consolidateModel.CompId;
                        consolidateFile.SiteId = consolidateModel.SiteId;
                        consolidateFile.Status = consolidateModel.Status;
                        consolidateFile.StorePurchasePO = consolidateModel.StorePurchasePO;
                        consolidateFile.ThirdPartyEmpPO = consolidateModel.ThirdPartyEmpPO;
                        consolidateFile.MgtPO = consolidateModel.MgtPO;

                        consolidateFile.TobaccoBack = consolidateModel.TobbacoB;
                        consolidateFile.TobaccoFront = consolidateModel.TobbacoF;
                        consolidateFile.LottoBack = consolidateModel.LottoBack;
                        consolidateFile.LottoFront = consolidateModel.LottoFront;
                        consolidateFile.WWFInventory = consolidateModel.WWFInv;
                        consolidateFile.MilkPhysical = consolidateModel.MilkPhy;
                        consolidateFile.E_CigBack = consolidateModel.E_CigBack;
                        consolidateFile.E_CigFront = consolidateModel.E_CigFront;

                        if (consolidateModel.FuelSaleAmount > 0M)
                            consolidateFile.FuelSaleAmount = consolidateModel.FuelSaleAmount;
                        if (consolidateModel.MerchandiseAmount > 0M)
                            consolidateFile.MerchandiseAmount = consolidateModel.MerchandiseAmount;

                        if (consolidateModel.ConsolidateFileId == 0)
                        {
                            consolidateFile.InitiateBy = consolidateModel.InitiateBy;
                            consolidateFile.InitiateDate = consolidateModel.InitiateDate;
                            db.tbl_ConsolidateFile.AddObject(consolidateFile);
                        }
                        db.SaveChanges();

                    }
                    return consolidateModel.ConsolidateFileId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        #endregion

        #region [Get Consolidate FileId]
        /// <summary>
        /// Data Provider- Get Consolidate FileId
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public decimal GetConsolidateFileId(string loginId, string sessionEntryDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_ConsolidateFile.Where(cc => cc.InitiateBy == loginId && cc.SaleDate == sessionEntryDate && cc.SiteId == SiteCode)
                    .Select(cc => cc.ConsolidateFileID).FirstOrDefault();
                return id;
            }
        }
        public decimal GetConsolidateFileIdBYDate(string sessionEntryDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_ConsolidateFile.Where(cc => cc.SaleDate == sessionEntryDate && cc.SiteId == SiteCode)
                    .Select(cc => cc.ConsolidateFileID).FirstOrDefault();
                return id;
            }
        }
        #endregion

        #region [Get Consolidate Record By Id]
        /// <summary>
        /// Data Provider- Get Consolidate Record By Id
        /// </summary>
        /// <param name="consolidateId"></param>
        /// <returns></returns>
        public ConsolidateModel GetConsolidateRecordById(decimal consolidateId, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                ConsolidateModel result = db.tbl_ConsolidateFile.Where(cc => cc.ConsolidateFileID == consolidateId && cc.SiteId == SiteCode)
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

        #region [Get Fuel and Merchandise Amount]
        /// <summary>
        /// Data Provider- Get Fuel and Merchandise Amount
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public EODFileModel GetFuelandMerchandiseAmount(string loginId, DateTime sessionEntryDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                EODFileModel result = db.tbl_EODFile.Where(cc => cc.InitBy == loginId && cc.InitDate == sessionEntryDate && cc.SiteId == SiteCode)
                    .Select(cc => new EODFileModel
                    {
                        FuelSale = cc.FuelSale ?? 0M,
                        CStore = cc.CStore ?? 0M,
                    }).FirstOrDefault();
                return result;
            }
        }
        #endregion

        public List<SalesDocVoucherModel> GetConsolidateForDEO(DateTime saleDocDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<SalesDocVoucherModel> result = db.Tbl_SalesDocVoucher.Where(cc => EntityFunctions.TruncateTime(cc.SaleDocDate) == EntityFunctions.TruncateTime(saleDocDate) && cc.SiteId == SiteCode).ToList()
                    .Select(cc => new SalesDocVoucherModel
                    {
                        SalesDocId = cc.SalesDocID,
                        ItemCategoryId = cc.ItemCategoryID,
                        ItemCategoryName = cc.Tbl_ItemCategory.ItemCategoryName,
                        TotalAmount = cc.TotalAmount,
                        Discount = cc.Discount,
                        Tax = cc.Tax,
                        ContainerDeposite = cc.ContainerDeposite,
                        TotalLotteryPayout = cc.TotalLotteryPayout,
                        TotalSafeDrop = cc.TotalSafeDrop,
                        TotalVendorPayout = cc.TotalVendorPayout,
                        OverShort = cc.OverShort,
                        SalesDocVoucherDetailModelList = cc.Tbl_SalesDocVoucherDetail.Select(ii => new SalesDocVoucherDetailModel
                        {
                            Pk_ItemId = ii.Pk_ItemId,
                            ItemName = ii.tbl_Item.Item,
                            UnitPrice = ii.UnitPrice,
                            Quantity = ii.Quantity,
                            NetAmount = ii.NetAmount,
                            VendorPayout = ii.VendorPayout,
                            LotteryPayout = ii.LotteryPayout,
                            SafeDrop = ii.SafeDrop,
                        }).ToList(),
                    }).ToList();
                return result;
            }
        }

        public ConsolidateModel GetFuelandMerchandiseAMtForDeo(string saleDocDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                ConsolidateModel result = db.tbl_ConsolidateFile.Where(cc => cc.SaleDate == saleDocDate && cc.SiteId == SiteCode).ToList()
                    .Select(cc => new ConsolidateModel
                    {
                        MerchandiseAmount = cc.MerchandiseAmount ?? 0M,
                        FuelSaleAmount = cc.FuelSaleAmount ?? 0M,
                        ConsolidateFileId=cc.ConsolidateFileID,
                    }).FirstOrDefault();
                return result;
            }
        }

        #region [Get Consolidate FileId For DEO]
        /// <summary>
        /// Data Provider- Get Consolidate FileId For DEO
        /// </summary>
        /// <param name="siteId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public decimal GetConsolidateFileIdForDeo(string siteId, string sessionEntryDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_ConsolidateFile.Where(cc => cc.SiteId == siteId && cc.SaleDate == sessionEntryDate)
                    .Select(cc => cc.ConsolidateFileID).FirstOrDefault();
                return id;
            }
        }
        #endregion

        public TenderDetailModel GetConsolidateAmountsForDEO(DateTime saleDocDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailModel result = db.TenderDetails.Where(cc => EntityFunctions.TruncateTime(cc.SaleDocDate) == EntityFunctions.TruncateTime(saleDocDate) && cc.SiteCode == SiteCode).ToList()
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
                       // MilkSale = cc.MilkSale ?? 0M,
                        //WWFSale = cc.WWFSale ?? 0M,
                        PhoneCardSale = cc.PhoneCardSale ?? 0M,
                        //GiftCardSale = cc.GiftCardSale ?? 0M,
                        //ActivationFee = cc.ActivationFee ?? 0M,
                        //OtherSale = cc.OtherSale ?? 0M,
                        //TotalOfCategoriesSale = cc.TotalOfCategoriesSale ?? 0M,
                        //DifferenceOfCategory = cc.DifferenceOfCategory ?? 0M,
                        //MerchandiseSale = cc.MerchandiseSale ?? 0M,
                        FuelSale = cc.FuelSale ?? 0M,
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
                        DEOComment = cc.DEOComment,
                        InitiateBy = cc.InitiateBy,
                        //Shortage = cc.Shortage ?? 0M,
                    }).FirstOrDefault();
                return result;
            }
        }
    }
}
