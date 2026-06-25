using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSDataProvider
{
    public class TenderProvider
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
                    decimal generateDocNo = db.TenderDetails.Count();
                    if (generateDocNo == 0) documentNumber = $"{str}1";
                    else documentNumber = str + (++generateDocNo);
                    return documentNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Save Update Tender Detail]
        /// <summary>
        /// Data Provider : Save Update Tender Detail
        /// </summary>
        /// <param name="tenderDetailMdel"></param>
        /// <returns></returns>
        public int SaveUpdateTenderDetail(TenderDetailModel tenderDetailMdel)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetail tenderDetail = new TenderDetail();
                if (tenderDetailMdel.TenderId > 0)
                {
                    tenderDetail = db.TenderDetails.Where(cc => cc.TenderID == tenderDetailMdel.TenderId).FirstOrDefault();
                }
                if (tenderDetail != null)
                {
                    tenderDetail.TenderID = tenderDetailMdel.TenderId;
                    tenderDetail.TenderDocNo = tenderDetailMdel.TenderDocNo;
                    tenderDetail.SiteCode = tenderDetailMdel.SiteCode;
                    tenderDetail.StrSessionDate = tenderDetailMdel.StrSessionDate;
                    tenderDetail.SaleDocDate = tenderDetailMdel.SaleDocDate;
                    //if (tenderDetailMdel.CStoreSale > 0M)
                    tenderDetail.CStoreSale = tenderDetailMdel.CStoreSale;
                    tenderDetail.CigaretteSales = tenderDetailMdel.CigaretteSales;
                    //if (tenderDetailMdel.TobaccoSale > 0M)
                    tenderDetail.TobaccoSale = tenderDetailMdel.TobaccoSale;
                    //if (tenderDetailMdel.OnlineLottoSale > 0M)
                    tenderDetail.OnlineLottoSale = tenderDetailMdel.OnlineLottoSale;
                    //if (tenderDetailMdel.ScratchandWin > 0M)
                    tenderDetail.ScratchandWin = tenderDetailMdel.ScratchandWin;
                    //if (tenderDetailMdel.MilkSale > 0M)
                    tenderDetail.BtleDeposit = tenderDetailMdel.BottleDepositSkipSale;
                    //if (tenderDetailMdel.WWFSale > 0M)
                    tenderDetail.SkipUberDoordeshSale = tenderDetailMdel.SkipDishesSale;
                    tenderDetail.TotalOnlineSale = tenderDetailMdel.TotalOnlineSale;
                    //if (tenderDetailMdel.PhoneCardSale > 0M)
                    tenderDetail.PhoneCardSale = tenderDetailMdel.PhoneCardActivationFeesSale;
                    tenderDetail.MiscChargesDep = tenderDetailMdel.MiscChargesDep;

                    tenderDetail.TotalCStoreSale = tenderDetailMdel.TotalCStoreSale;
                    tenderDetail.MilkSale = tenderDetailMdel.MilkSale;
                    tenderDetail.WWFSale = tenderDetailMdel.WWFSale;
                    tenderDetail.OtherSale = tenderDetailMdel.OtherSale;
                    tenderDetail.DEOComment = tenderDetailMdel.DEOComment;
                    tenderDetail.GSTCollected = tenderDetailMdel.GSTCollected;
                    tenderDetail.PSTCollected = tenderDetailMdel.PSTCollected;
                    tenderDetail.PDIvsCStoreSale = tenderDetailMdel.PDIvsCStoreSale;
                    tenderDetail.TotalNonCash = tenderDetailMdel.TotalNonCash;
                    if (tenderDetailMdel.App1 != null)
                        tenderDetail.App1 = tenderDetailMdel.App1;
                    if (tenderDetailMdel.App2 != null)
                        tenderDetail.App2 = tenderDetailMdel.App2;
                    if (tenderDetailMdel.App3 != null)
                        tenderDetail.App3 = tenderDetailMdel.App3;
                    tenderDetail.Status = tenderDetailMdel.Status;
                    if (tenderDetailMdel.TenderId == 0)
                    {
                        tenderDetail.InitiateBy = tenderDetailMdel.InitiateBy;
                        tenderDetail.InitiateDate = DateTime.Now;
                        db.TenderDetails.AddObject(tenderDetail);
                    }

                    db.SaveChanges();
                }
                return tenderDetailMdel.TenderId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        #endregion

        public decimal GetTenderIdByDate(string strSessionDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal tenderId = db.TenderDetails.Where(cc => cc.StrSessionDate == strSessionDate && cc.SiteCode == SiteCode)
                    .Select(cc => cc.TenderID).FirstOrDefault();
                return tenderId;
            }
        }

        #region [Get Tender Detail]
        /// <summary>
        /// Data Provider : Get Tender Detail
        /// </summary>
        /// <param name="tenderId"></param>
        /// <returns></returns>
        public TenderDetailModel GetTenderDetailById(decimal tenderId, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailModel tenderDetail = db.TenderDetails.Where(cc => cc.TenderID == tenderId && cc.SiteCode == SiteCode)
               .Select(cc => new TenderDetailModel
               {
                   TenderId = cc.TenderID,
                   TenderDocNo = cc.TenderDocNo,
                   StrSessionDate = cc.StrSessionDate,
                   SaleDocDate = cc.SaleDocDate,
                   CStoreSale = cc.CStoreSale ?? 0M,
                   TobaccoSale = cc.TobaccoSale ?? 0M,
                   TotalOnlineSale = cc.TotalOnlineSale ?? 0M,
                   ScratchandWin = cc.ScratchandWin ?? 0M,
                   BottleDepositSkipSale = cc.BtleDeposit ?? 0M,
                   SkipDishesSale = cc.SkipUberDoordeshSale ?? 0M,
                   PhoneCardActivationFeesSale = cc.PhoneCardSale ?? 0M,
                   MiscChargesDep = cc.MiscChargesDep ?? 0M,
                   PDIvsCStoreSale = cc.PDIvsCStoreSale ?? 0M,
                   TotalNonCash = cc.TotalNonCash ?? 0M,
                   TotalCStoreSale = cc.TotalCStoreSale ?? 0M,
                   OnlineLottoSale = cc.OnlineLottoSale ?? 0M,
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
                   IsApproved = cc.IsApproved ?? false,
                   DEOComment = cc.DEOComment,
                   InitiateBy = cc.InitiateBy,
                   CigaretteSales = cc.CigaretteSales ?? 0M,
                   GSTCollected = cc.GSTCollected ?? 0M,
                   PSTCollected = cc.PSTCollected ?? 0M,
                   MilkSale = cc.MilkSale ?? 0M,
                   WWFSale = cc.WWFSale ?? 0M,
                   OtherSale = cc.OtherSale ?? 0M
                   // CarWash = cc.CarWash ?? 0M,
               }).FirstOrDefault();
                return tenderDetail;
            }
        }
        #endregion
        #region Park 
        public int SaveUpdateParkTenderDetail(TenderDetailParkModel tenderDetailMdel)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailsPark tenderDetail = new TenderDetailsPark();
                if (tenderDetailMdel.ParkTenderID > 0) tenderDetail = db.TenderDetailsParks.Where(cc => cc.ParkTenderID == tenderDetailMdel.ParkTenderID).FirstOrDefault();
                if (tenderDetail != null)
                {
                    tenderDetail.ParkTenderID = tenderDetailMdel.ParkTenderID;
                    tenderDetail.TenderDocNo = tenderDetailMdel.TenderDocNo;
                    tenderDetail.StrSessionDate = tenderDetailMdel.StrSessionDate;
                    tenderDetail.SaleDocDate = tenderDetailMdel.SaleDocDate;
                    tenderDetail.FuelSale = tenderDetailMdel.FuelSale;
                    tenderDetail.TotalPOS = tenderDetailMdel.TotalPos;
                    tenderDetail.TotalFuelVolumeLiters = tenderDetailMdel.FuelVolumeLiters;
                    tenderDetail.JournieFuelMerchReimbursement = tenderDetailMdel.JournieFuel;
                    tenderDetail.DifferencePOS = tenderDetailMdel.DifferencePOS;
                    tenderDetail.TotalDailyRent = tenderDetailMdel.TotalDailyRent;
                    tenderDetail.TotalDailyCharges = tenderDetailMdel.TotalDailyCharges;
                    tenderDetail.TotalDailyCredits = tenderDetailMdel.TotalDailyCredits;
                    tenderDetail.Settlements = tenderDetailMdel.Settlements;
                    tenderDetail.DifferenceSettlements = tenderDetailMdel.DifferenceSettlements;
                    tenderDetail.DifferenceEFTNotifications = tenderDetailMdel.DiffEFTNotification;

                    tenderDetail.TotalFuelVolume = tenderDetailMdel.TotalFuelVolumePDI;
                    tenderDetail.TotalFuelSale = tenderDetailMdel.TotalFuelSalePDI;
                    tenderDetail.TotalNonCashTransaction = tenderDetailMdel.TotalNonCash;
                    tenderDetail.GiftCardSale = tenderDetailMdel.GiftCardPDI;
                    tenderDetail.RentableSaleGMRent = tenderDetailMdel.RentableSalesGMRent;
                    tenderDetail.CigaretteSale = tenderDetailMdel.CigaretteSale;
                    tenderDetail.CarWashRent = tenderDetailMdel.CarWashRent;
                    tenderDetail.SkipRent = tenderDetailMdel.SkipRent;
                    tenderDetail.SkipRentGST = tenderDetailMdel.SkipRentGst;
                    tenderDetail.UberEatsRent = tenderDetailMdel.UberEatsRent;
                    tenderDetail.UberEatsGst = tenderDetailMdel.UberEatsGst;
                    tenderDetail.DoordashRent = tenderDetailMdel.DoordashRent;
                    tenderDetail.DoordashRentGst = tenderDetailMdel.DoordashRentGst;
                    tenderDetail.SkipUberDoordashAdjustments = tenderDetailMdel.SkipUberDoordashAdjustments;
                    tenderDetail.FuelCommission = tenderDetailMdel.FuelCommission;
                    tenderDetail.GstReceivedOnFuelCommission = tenderDetailMdel.GstReceivedOnFuelCommission;
                    tenderDetail.SkipCstoreSaleandGstRefund = tenderDetailMdel.SkipCstoreSaleandGstRefund;
                    tenderDetail.DoordashCstoreSaleandGstRefund = tenderDetailMdel.DoordashRentGst;
                    tenderDetail.UberCstoreSaleandGstRefund = tenderDetailMdel.UberCstoreSaleandGstRefund;
                    tenderDetail.OtherCharges = tenderDetailMdel.OtherCharges;
                    tenderDetail.OtherCredits = tenderDetailMdel.OtherCredits;
                    tenderDetail.TotalSettlementfromPDI = tenderDetailMdel.TotalSettlementfromPDI;
                    tenderDetail.EFTNotification = tenderDetailMdel.EFTNotification;
                    tenderDetail.SiteCode = tenderDetailMdel.SiteCode;
                    tenderDetail.GrandTotalGSTPaid = tenderDetailMdel.GrandTotalGSTPaid;
                    tenderDetail.Remark = tenderDetailMdel.Remark;
                    tenderDetail.TotalGstPaidOnRentableSales = tenderDetailMdel.TotalGstpaidonRentable;
                    tenderDetail.DifferencePOS = tenderDetailMdel.DiffPOS;
                    tenderDetail.IsApproved = tenderDetailMdel.IsApproved;
                    tenderDetail.IsReturned = tenderDetailMdel.IsReturned;
                    if (tenderDetailMdel.ParkTenderID == 0)
                    {
                        db.TenderDetailsParks.AddObject(tenderDetail);
                    }
                    db.SaveChanges();
                }
                return tenderDetailMdel.ParkTenderID > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        public int SaveUpdateParkTenderDetailNew(TenderDetailParkModel tenderDetailMdel)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailsPark tenderDetail = new TenderDetailsPark();
                if (tenderDetailMdel.ParkTenderID > 0) tenderDetail = db.TenderDetailsParks.Where(cc => cc.ParkTenderID == tenderDetailMdel.ParkTenderID).FirstOrDefault();
                if (tenderDetail != null)
                {
                    tenderDetail.ParkTenderID = tenderDetailMdel.ParkTenderID;
                    tenderDetail.TenderDocNo = tenderDetailMdel.TenderDocNo;
                    tenderDetail.StrSessionDate = tenderDetailMdel.StrSessionDate;
                    tenderDetail.SaleDocDate = tenderDetailMdel.SaleDocDate;
                    tenderDetail.SiteCode = tenderDetailMdel.SiteCode;
                    tenderDetail.Remark = tenderDetailMdel.Remark;
                    tenderDetail.IsApproved = tenderDetailMdel.IsApproved;
                    tenderDetail.IsReturned = tenderDetailMdel.IsReturned;

                    tenderDetail.FuelSale = tenderDetailMdel.FuelSale;
                    tenderDetail.TotalPOS = tenderDetailMdel.TotalPos;
                    tenderDetail.TotalFuelVolumeLiters = tenderDetailMdel.FuelVolumeLiters;
                    tenderDetail.JournieFuelMerchReimbursement = tenderDetailMdel.JournieFuelMerchReimbursement;
                    tenderDetail.DifferencePOS = tenderDetailMdel.DifferencePOS;
                    tenderDetail.TotalDailyRent = tenderDetailMdel.TotalDailyRent;
                    tenderDetail.TotalDailyCharges = tenderDetailMdel.TotalDailyCharges;
                    tenderDetail.TotalDailyCredits = tenderDetailMdel.TotalDailyCredits;
                    tenderDetail.Settlements = tenderDetailMdel.Settlements;
                    tenderDetail.DifferenceSettlements = tenderDetailMdel.DifferenceSettlements;
                    tenderDetail.DifferenceEFTNotifications = tenderDetailMdel.DiffEFTNotification;
                    tenderDetail.EFTNotification = tenderDetailMdel.EFTNotification;

                    tenderDetail.TotalFuelSale = tenderDetailMdel.TotalFuelSalePDI;
                    tenderDetail.FixedRent = tenderDetailMdel.FixedRent;
                    tenderDetail.GiftCardSale = tenderDetailMdel.GiftCardPDI;
                    tenderDetail.SkipUberDoordashAdjustments = tenderDetailMdel.SkipUberDoordashAdjustments;
                    tenderDetail.AdjustmentCharges = tenderDetailMdel.AdjustmentCharges;
                    tenderDetail.OtherCharges = tenderDetailMdel.OtherCharges;
                    tenderDetail.GrandTotalGSTPaid = tenderDetailMdel.GrandTotalGSTPaid;

                    tenderDetail.TotalNonCashTransaction = tenderDetailMdel.TotalNonCash;
                    tenderDetail.FuelCommission = tenderDetailMdel.FuelCommission;
                    tenderDetail.GstReceivedOnFuelCommission = tenderDetailMdel.GstReceivedOnFuelCommission;
                    tenderDetail.PromoDrivenDiscounts = tenderDetailMdel.PromoDrivenDiscounts;
                    tenderDetail.SkipCstoreSaleandGstRefund = tenderDetailMdel.SkipCstoreSaleandGstRefund;
                    tenderDetail.UberCstoreSaleandGstRefund = tenderDetailMdel.UberCstoreSaleandGstRefund;
                    tenderDetail.DoordashCstoreSaleandGstRefund = tenderDetailMdel.DoordashCstoreSaleandGstRefund;
                    tenderDetail.AeroplanMerchReimbursement = tenderDetailMdel.AeroplanMerchReimbursement;
                    tenderDetail.AeroplanFuelReimbursement = tenderDetailMdel.AeroplanFuelReimbursement;
                    tenderDetail.JournieFuelReimbursement = tenderDetailMdel.JournieFuelReimbursement;
                    tenderDetail.CarWashRent = tenderDetailMdel.JournieMerchReimbursement;
                    tenderDetail.AdjustmentCredits = tenderDetailMdel.AdjustmentCredits;
                    tenderDetail.OtherCredits = tenderDetailMdel.OtherCredits;
                    tenderDetail.TotalGstPaidOnRentableSales = tenderDetailMdel.TotalGstpaidonRentable;
                    tenderDetail.TotalSettlementfromPDI = tenderDetailMdel.TotalSettlementfromPDI;

                    if (tenderDetailMdel.ParkTenderID == 0)
                    {
                        db.TenderDetailsParks.AddObject(tenderDetail);
                    }
                    db.SaveChanges();
                }
                return tenderDetailMdel.ParkTenderID > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        public TenderDetailParkModel GetParkTenderDetailByIdNew(decimal tenderId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailParkModel tenderDetail = db.TenderDetailsParks.Where(cc => cc.ParkTenderID == tenderId)
               .Select(cc => new TenderDetailParkModel
               {
                   ParkTenderID = cc.ParkTenderID,
                   TenderDocNo = cc.TenderDocNo,
                   StrSessionDate = cc.StrSessionDate,
                   SaleDocDate = cc.SaleDocDate,
                   SiteCode = cc.SiteCode,
                   Remark = cc.Remark,
                   IsApproved = cc.IsApproved ?? false,
                   IsReturned = cc.IsReturned ?? false,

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
                   DiffEFTNotification = cc.DifferenceEFTNotifications ?? 0M,
                   EFTNotification = cc.EFTNotification ?? 0M,

                   TotalFuelSale = cc.TotalFuelSale ?? 0M,
                   FixedRent = cc.FixedRent ?? 0M,
                   GiftCardSale = cc.GiftCardSale ?? 0M,
                   SkipUberDoordashAdjustments = cc.SkipUberDoordashAdjustments ?? 0M,
                   AdjustmentCharges = cc.AdjustmentCharges ?? 0M,
                   OtherCharges = cc.OtherCharges ?? 0M,
                   GrandTotalGSTPaid = cc.GrandTotalGSTPaid ?? 0M,

                   TotalNonCashTransaction = cc.TotalNonCashTransaction ?? 0M,
                   FuelCommission = cc.FuelCommission ?? 0M,
                   GstReceivedOnFuelCommission = cc.GstReceivedOnFuelCommission ?? 0M,
                   PromoDrivenDiscounts = cc.PromoDrivenDiscounts ?? 0M,
                   SkipCstoreSaleandGstRefund = cc.SkipCstoreSaleandGstRefund ?? 0M,
                   UberCstoreSaleandGstRefund = cc.UberCstoreSaleandGstRefund ?? 0M,
                   DoordashCstoreSaleandGstRefund = cc.DoordashCstoreSaleandGstRefund ?? 0M,
                   AeroplanMerchReimbursement = cc.AeroplanMerchReimbursement ?? 0M,
                   AeroplanFuelReimbursement = cc.AeroplanFuelReimbursement ?? 0M,
                   JournieFuelReimbursement = cc.JournieFuelReimbursement ?? 0M,
                   JournieMerchReimbursement = cc.CarWashRent ?? 0M,
                   AdjustmentCredits = cc.AdjustmentCredits ?? 0M,
                   OtherCredits = cc.OtherCredits ?? 0M,
                   TotalGstPaidOnRentableSales = cc.TotalGstPaidOnRentableSales ?? 0M,
                   TotalSettlementfromPDI = cc.TotalSettlementfromPDI ?? 0M
               }).FirstOrDefault();
                return tenderDetail;
            }
        }
        public decimal GetTenderIdByDate(DateTime strSessionDate,string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal tenderId = db.TenderDetails.Where(cc => cc.SaleDocDate == strSessionDate && cc.SiteCode== SiteCode)
                    .Select(cc => cc.TenderID).FirstOrDefault();
                return tenderId;
            }
        }
        public decimal GetParkTenderIdByDate(string strSessionDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal tenderId = db.TenderDetailsParks.Where(cc => cc.StrSessionDate == strSessionDate && cc.SiteCode == SiteCode)
                    .Select(cc => cc.ParkTenderID).FirstOrDefault();
                return tenderId;
            }
        }
        public TenderDetailParkModel GetParkTenderDetailById(decimal tenderId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailParkModel tenderDetail = db.TenderDetailsParks.Where(cc => cc.ParkTenderID == tenderId)
               .Select(cc => new TenderDetailParkModel
               {
                   ParkTenderID = cc.ParkTenderID,
                   TenderDocNo = cc.TenderDocNo,
                   StrSessionDate = cc.StrSessionDate,
                   SaleDocDate = cc.SaleDocDate,
                   TotalFuelVolume = cc.TotalFuelVolume ?? 0M,
                   TotalFuelSale = cc.TotalFuelSale ?? 0M,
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
                   FuelCommission = cc.FuelCommission ?? 0M,
                   GstReceivedOnFuelCommission = cc.GstReceivedOnFuelCommission ?? 0M,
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
                   IsApproved = cc.IsApproved ?? false,
                   SiteCode = cc.SiteCode,
                   GrandTotalGSTPaid = cc.GrandTotalGSTPaid ?? 0M,
                   Remark = cc.Remark                   
               }).FirstOrDefault();
                return tenderDetail;
            }
        }
        public SalesDocVoucherModel GetTotalFuelSale(string strSessionDate, string docNumber)
        {
            DateTime saleDocDate = Convert.ToDateTime(strSessionDate);
            SalesDocVoucherModel salesDocVoucher = new SalesDocVoucherModel();
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<Tbl_SalesDocVoucher> salesDocVoucherList = db.Tbl_SalesDocVoucher.Where(cc => cc.SaleDocDate == saleDocDate).ToList();
                if (salesDocVoucherList != null && salesDocVoucherList.Count > 0)
                {
                    foreach (var item in salesDocVoucherList)
                    {
                        if (item.SaleDocNo.ToLower().Contains("fsl-"))
                        {
                            salesDocVoucher.SaleDocNo = item.SaleDocNo;
                            salesDocVoucher.SalesDocId = item.SalesDocID;
                            salesDocVoucher.TotalAmount = item.TotalAmount;
                        }
                    }
                }
                return salesDocVoucher;
            }
        }
        public decimal GetTotalFuelVolume(decimal saleDocID)
        {
            decimal totalVolume = 0M;
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<Tbl_SalesDocVoucherDetail> salesDocVoucherList = db.Tbl_SalesDocVoucherDetail.Where(cc => cc.SalesDocID == saleDocID).ToList();
                if (salesDocVoucherList != null && salesDocVoucherList.Count > 0)
                {
                    foreach (var item in salesDocVoucherList)
                    {
                        totalVolume = totalVolume + item.Quantity;
                    }
                }
            }
            return totalVolume;
        }
        #endregion

        #region Husky
        public int SaveUpdateHuskyTenderDetail(TenderDetailsHuskyModel tenderDetailMdel)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailsHusky tenderDetail = new TenderDetailsHusky();
                if (tenderDetailMdel.HuskyTenderID > 0) tenderDetail = db.TenderDetailsHuskies.Where(cc => cc.HuskyTenderID == tenderDetailMdel.HuskyTenderID).FirstOrDefault();
                if (tenderDetail != null)
                {
                    tenderDetail.HuskyTenderID = tenderDetailMdel.HuskyTenderID;
                    tenderDetail.TenderDocNo = tenderDetailMdel.TenderDocNo;
                    tenderDetail.StrSessionDate = tenderDetailMdel.StrSessionDate;
                    tenderDetail.SaleDocDate = tenderDetailMdel.SaleDocDate;
                    if (tenderDetailMdel.TotalSale > 0M)
                        tenderDetail.TotalSale = tenderDetailMdel.TotalSale;
                    if (tenderDetailMdel.Code100MotorFuelSale > 0M)
                        tenderDetail.Code100MotorFuelSale = tenderDetailMdel.Code100MotorFuelSale;
                    if (tenderDetailMdel.Code2CigaretteSale > 0M)
                        tenderDetail.Code2CigaretteSale = tenderDetailMdel.Code2CigaretteSale;
                    if (tenderDetailMdel.Code3TobaccoSale > 0M)
                        tenderDetail.Code3TobaccoSale = tenderDetailMdel.Code3TobaccoSale;
                    if (tenderDetailMdel.Code27LottoSale > 0M)
                        tenderDetail.Code27LottoSale = tenderDetailMdel.Code27LottoSale;
                    if (tenderDetailMdel.Code32PhonePrepaidCards > 0M)
                        tenderDetail.Code32PhonePrepaidCards = tenderDetailMdel.Code32PhonePrepaidCards;
                    if (tenderDetailMdel.Code34FinancialCards > 0M)
                        tenderDetail.Code34FinancialCards = tenderDetailMdel.Code34FinancialCards;
                    if (tenderDetailMdel.Code89DepositEnvironment > 0M)
                        tenderDetail.Code89DepositEnvironment = tenderDetailMdel.Code89DepositEnvironment;
                    if (tenderDetailMdel.GSTCollected > 0M)
                        tenderDetail.GSTCollected = tenderDetailMdel.GSTCollected;
                    if (tenderDetailMdel.GSTonVape > 0M)
                        tenderDetail.GSTonVape = tenderDetailMdel.GSTonVape;
                    if (tenderDetailMdel.PSTCollected > 0M)
                        tenderDetail.PSTCollected = tenderDetailMdel.PSTCollected;
                    if (tenderDetailMdel.VapePST > 0M)
                        tenderDetail.VapePST = tenderDetailMdel.VapePST;
                    if (tenderDetailMdel.GSTHSTFuel > 0M)
                        tenderDetail.GSTHSTFuel = tenderDetailMdel.GSTHSTFuel;
                    if (tenderDetailMdel.MerchandiseSale > 0M)
                        tenderDetail.MerchandiseSale = tenderDetailMdel.MerchandiseSale;
                    if (tenderDetailMdel.FuelVolumeLitres > 0M)
                        tenderDetail.FuelVolumeLitres = tenderDetailMdel.FuelVolumeLitres;
                    if (tenderDetailMdel.CreditPaymentTypeTotal > 0M)
                        tenderDetail.CreditPaymentTypeTotal = tenderDetailMdel.CreditPaymentTypeTotal;
                    if (tenderDetailMdel.HuskyRewards > 0M)
                        tenderDetail.HuskyRewards = tenderDetailMdel.HuskyRewards;
                    if (tenderDetailMdel.TotalPOS > 0M)
                        tenderDetail.TotalPOS = tenderDetailMdel.TotalPOS;
                    if (tenderDetailMdel.FuelSaleSettlement > 0M)
                        tenderDetail.FuelSaleSettlement = tenderDetailMdel.FuelSaleSettlement;
                    if (tenderDetailMdel.FuelCommissionIncludingGST > 0M)
                        tenderDetail.FuelCommissionIncludingGST = tenderDetailMdel.FuelCommissionIncludingGST;
                    if (tenderDetailMdel.RentAdjustment > 0M)
                        tenderDetail.RentAdjustment = tenderDetailMdel.RentAdjustment;
                    if (tenderDetailMdel.RentAdjustmentGST > 0M)
                        tenderDetail.RentAdjustmentGST = tenderDetailMdel.RentAdjustmentGST;
                    if (tenderDetailMdel.DebitCardPaid > 0M)
                        tenderDetail.DebitCardPaid = tenderDetailMdel.DebitCardPaid;
                    if (tenderDetailMdel.OtherCredits > 0M)
                        tenderDetail.OtherCredits = tenderDetailMdel.OtherCredits;
                    if (tenderDetailMdel.OtherCharges > 0M)
                        tenderDetail.OtherCharges = tenderDetailMdel.OtherCharges;
                    if (tenderDetailMdel.Status > 0M)
                        tenderDetail.C4348Status = tenderDetailMdel.Status;
                    if (tenderDetailMdel.EFTNotification > 0M)
                        tenderDetail.EFTNotification = tenderDetailMdel.EFTNotification;
                    //tenderDetail.DEOComment = tenderDetailMdel.DEOComment;
                    tenderDetail.TotalDailyCredits = tenderDetailMdel.TotalDailyCredits;
                    tenderDetail.DifferenceFuelSale = tenderDetailMdel.DifferenceFuelSale;
                    tenderDetail.DifferencePOS = tenderDetailMdel.DifferencePOS;
                    tenderDetail.DifferenceEFTNotifications = tenderDetailMdel.DifferenceEFTNotifications;
                    tenderDetail.NetRent = tenderDetailMdel.NetRent;
                    tenderDetail.GSTPaidOnRent = tenderDetailMdel.GSTPaidOnRent;
                    tenderDetail.NetFuelCommission = tenderDetailMdel.NetFuelCommission;
                    tenderDetail.GSTReceivedOnFuelCommission = tenderDetailMdel.GSTReceivedOnFuelCommission;
                    tenderDetail.TotalDebit = tenderDetailMdel.TotalDebit;
                    tenderDetail.TotalCredit = tenderDetailMdel.TotalCredit;
                    tenderDetail.Settlement = tenderDetailMdel.Settlement;
                    tenderDetail.SettlementDifference = tenderDetailMdel.SettlementDifference;
                    if (tenderDetailMdel.HuskyTenderID == 0)
                    {
                        tenderDetail.InitiateBy = tenderDetailMdel.InitiateBy;
                        tenderDetail.InitiateDate = DateTime.Now;
                        db.TenderDetailsHuskies.AddObject(tenderDetail);
                    }
                    db.SaveChanges();
                }
                return tenderDetailMdel.HuskyTenderID > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        public decimal GetHuskyTenderIdByDate(string strSessionDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal tenderId = db.TenderDetailsHuskies.Where(cc => cc.StrSessionDate == strSessionDate)
                    .Select(cc => cc.HuskyTenderID).FirstOrDefault();
                return tenderId;
            }
        }
        public TenderDetailsHuskyModel GetHuskyTenderDetailById(decimal tenderId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                TenderDetailsHuskyModel tenderDetail = db.TenderDetailsHuskies.Where(cc => cc.HuskyTenderID == tenderId)
               .Select(cc => new TenderDetailsHuskyModel
               {
                   HuskyTenderID = cc.HuskyTenderID,
                   TenderDocNo = cc.TenderDocNo,
                   StrSessionDate = cc.StrSessionDate,
                   SaleDocDate = cc.SaleDocDate,
                   TotalSale = cc.TotalSale ?? 0M,
                   Code100MotorFuelSale = cc.Code100MotorFuelSale ?? 0M,
                   Code2CigaretteSale = cc.Code2CigaretteSale ?? 0M,
                   Code3TobaccoSale = cc.Code3TobaccoSale ?? 0M,
                   Code27LottoSale = cc.Code27LottoSale ?? 0M,
                   Code32PhonePrepaidCards = cc.Code32PhonePrepaidCards ?? 0M,
                   Code34FinancialCards = cc.Code34FinancialCards ?? 0M,
                   Code89DepositEnvironment = cc.Code89DepositEnvironment ?? 0M,
                   GSTCollected = cc.GSTCollected ?? 0M,
                   GSTonVape = cc.GSTonVape ?? 0M,
                   PSTCollected = cc.PSTCollected ?? 0M,
                   VapePST = cc.VapePST ?? 0M,
                   GSTHSTFuel = cc.GSTHSTFuel ?? 0M,
                   MerchandiseSale = cc.MerchandiseSale ?? 0M,
                   FuelVolumeLitres = cc.FuelVolumeLitres ?? 0M,
                   CreditPaymentTypeTotal = cc.CreditPaymentTypeTotal ?? 0M,
                   HuskyRewards = cc.HuskyRewards ?? 0M,
                   TotalPOS = cc.TotalPOS ?? 0M,
                   FuelSaleSettlement = cc.FuelSaleSettlement ?? 0M,
                   FuelCommissionIncludingGST = cc.FuelCommissionIncludingGST ?? 0M,
                   RentAdjustment = cc.RentAdjustment ?? 0M,
                   RentAdjustmentGST = cc.RentAdjustmentGST ?? 0M,
                   DebitCardPaid = cc.DebitCardPaid ?? 0M,
                   Status = cc.C4348Status ?? 0M,
                   OtherCredits = cc.OtherCredits ?? 0M,
                   OtherCharges = cc.OtherCharges ?? 0M,
                   EFTNotification = cc.EFTNotification ?? 0M,
                   TotalDailyCredits = cc.TotalDailyCredits ?? 0M,
                   DifferenceFuelSale = cc.DifferenceFuelSale ?? 0M,
                   DifferencePOS = cc.DifferencePOS ?? 0M,
                   DifferenceEFTNotifications = cc.DifferenceEFTNotifications ?? 0M,
                   NetRent = cc.NetRent ?? 0M,
                   GSTPaidOnRent = cc.GSTPaidOnRent ?? 0M,
                   NetFuelCommission = cc.NetFuelCommission ?? 0M,
                   GSTReceivedOnFuelCommission = cc.GSTReceivedOnFuelCommission ?? 0M,
                   TotalDebit = cc.TotalDebit ?? 0M,
                   TotalCredit = cc.TotalCredit ?? 0M,
                   Settlement = cc.Settlement ?? 0M,
                   SettlementDifference = cc.SettlementDifference ?? 0M,
                   InitiateDate = cc.InitiateDate ?? DateTime.Now,
                   //DEOComment = cc.DEOComment,
                   InitiateBy = cc.InitiateBy,
                   ApprovedDate = cc.ApprovedDate ?? DateTime.Now,
               }).FirstOrDefault();
                return tenderDetail;
            }
        }
        #endregion

    }
}
