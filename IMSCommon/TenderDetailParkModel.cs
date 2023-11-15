using System;

namespace IMSCommon
{
    public class TenderDetailParkModel
    {
        public decimal ParkTenderID { get; set; }
        public string SiteName { get; set; }
        public string TenderDocNo { get; set; }
        public string StrSessionDate { get; set; }
        public DateTime SaleDocDate { get; set; }
        public decimal CStoreSale { get; set; }
        public decimal CigaretteSale { get; set; }
        public decimal TobaccoSale { get; set; }
        public decimal OnlineLottoSale { get; set; }
        public decimal ScratchandWin { get; set; }
        public decimal BottleDepositSkipSale { get; set; }
        public decimal SkipDishesSale { get; set; }
        public decimal PhoneCardActivationFeesSale { get; set; }
        public decimal GiftCardSale { get; set; }
        public decimal GiftCardGiftCertificates { get; set; }
        public decimal OtherSale { get; set; }
        public decimal TotalOfCategoriesSale { get; set; }
        public decimal DifferenceOfCategory { get; set; }
        public decimal MerchandiseSale { get; set; }
        public decimal FuelSale { get; set; }
        public decimal Tax { get; set; }
        public decimal ContainerDeposit { get; set; }
        public decimal Discount { get; set; }
        public decimal GiftCardActivationFee { get; set; }
        public decimal TotalOfSaleandTax { get; set; }
        public decimal TotalFuelSale { get; set; }
        public decimal TotalVolume { get; set; }
        public decimal TotalPOS { get; set; }
        public decimal Coupons { get; set; }
        public decimal DifferencePOS { get; set; }
        public decimal TotalDailyRent { get; set; }
        public decimal TotalDailyCharges { get; set; }
        public decimal TotalDailyCredits { get; set; }
        public decimal Settlements { get; set; }
        public decimal DifferenceSettlements { get; set; }
        public decimal DifferenceEFTNotifications { get; set; }
        public decimal TotalNonCashTransactions { get; set; }
        public decimal GiftCard { get; set; }
        public decimal RentableSaleGMRent { get; set; }
        public decimal CigaretteGMRent { get; set; }
        public decimal TotalGSTPaid { get; set; }
        public decimal FuelCommission { get; set; }
        public decimal GSTFuelCommision { get; set; }
        public decimal SkipCStoreSaleAndGSTRefund { get; set; }
        public decimal TotalSettlement { get; set; }
        public decimal EFTNotification { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal OtherCredits { get; set; }
        public string DEOComment { get; set; }
        public string InitiateBy { get; set; }
        public DateTime InitiateDate { get; set; }
        public DateTime ApprovedDate { get; set; }
        public decimal TotalFuelSalePDI { get; set; }
        public decimal TotalFuelVolumePDI { get; set; }
        public decimal TotalFuelVolume { get; set; }
        public decimal TotalNonCash { get; set; }
        public decimal GiftCardPDI { get; set; }
        public decimal RentableSalesGMRent { get; set; }
        public decimal SkipRent { get; set; }
        public decimal SkipRentGst { get; set; }
        public decimal UberEatsRent { get; set; }
        public decimal UberEatsGst { get; set; }
        public decimal DoordashRent { get; set; }
        public decimal DoordashRentGst { get; set; }
        public decimal SkipUber { get; set; }
        public decimal GSTFuelCommission { get; set; }
        public decimal SkpiCstoreGSTRefund { get; set; }
        public decimal TotalPos { get; set; }
        public decimal FuelVolumeLiters { get; set; }
        public decimal JournieFuel { get; set; }
        public decimal DiffPOS { get; set; }
        public decimal DiffEFTNotification { get; set; }
        public decimal skpiCstoreGSTRefund { get; set; }
        public string SiteCode { get; set; }
        public decimal CarWashRent { get; set; }
        public decimal GrandTotalGSTPaid { get; set; }
        public decimal GstReceivedOnFuelCommission { get; set; }
        public decimal UberCstoreSaleandGstRefund { get; set; }
        public decimal TotalNonCashTransaction { get; set; }
        public decimal TotalGstPaidOnRentableSales { get; set; }
        public decimal SkipRentGST { get; set; }
        public decimal SkipUberDoordashAdjustments { get; set; }
        public decimal SkipCstoreSaleandGstRefund { get; set; }
        public decimal DoordashCstoreSaleandGstRefund { get; set; }
        public decimal TotalSettlementfromPDI { get; set; }
        public decimal TotalFuelVolumeLiters { get; set; }
        public decimal JournieFuelMerchReimbursement { get; set; }
        public decimal TotalGstpaidonRentable { get; set; }
        public string Remark { get; set; }
        public decimal PSTFuelCommision { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal SumOfTotalFuelSale { get; set; }
        public decimal SumOfTotalFuelVolume { get; set; }
        public decimal SumOfFuelCommission { get; set; }
        public decimal SumOfGSTFuelCommision { get; set; }
        public decimal SumOfGstReceivedOnFuelCommission { get; set; }
        public decimal SumOfTotalNonCashTransaction { get; set; }
        public decimal SumOfGiftCardSale { get; set; }
        public decimal SumOfRentableSaleGMRent { get; set; }
        public decimal SumOfCigaretteSale { get; set; }
        public decimal SumOfCarWashRent { get; set; }
        public decimal SumOfTotalGstPaidOnRentableSales { get; set; }
        public decimal SumOfSkipRent { get; set; }
        public decimal SumOfSkipRentGST { get; set; }
        public decimal SumOfUberEatsRent { get; set; }
        public decimal SumOfUberEatsGst { get; set; }
        public decimal SumOfDoordashRent { get; set; }
        public decimal SumOfDoordashRentGst { get; set; }
        public decimal SumOfSkipUberDoordashAdjustments { get; set; }
        public decimal SumOfSkipCstoreSaleandGstRefund { get; set; }
        public decimal SumOfDoordashCstoreSaleandGstRefund { get; set; }
        public decimal SumOfUberCstoreSaleandGstRefund { get; set; }
        public decimal SumOfOtherCharges { get; set; }
        public decimal SumOfOtherCredits { get; set; }
        public decimal SumOfTotalSettlementfromPDI { get; set; }
        public decimal SumOfEFTNotification { get; set; }
        public decimal SumOfFuelSale { get; set; }
        public decimal SumOfTotalPOS { get; set; }
        public decimal SumOfTotalFuelVolumeLiters { get; set; }
        public decimal SumOfJournieFuelMerchReimbursement { get; set; }
        public decimal SumOfDifferencePOS { get; set; }
        public decimal SumOfTotalDailyRent { get; set; }
        public decimal SumOfTotalDailyCharges { get; set; }
        public decimal SumOfTotalDailyCredits { get; set; }
        public decimal SumOfSettlements { get; set; }
        public decimal SumOfDifferenceSettlements { get; set; }
        public decimal SumOfDifferenceEFTNotifications { get; set; }
        public decimal SumOfGrandTotalGSTPaid { get; set; }
<<<<<<< .mine





=======


        public decimal SkipRentGstVal { get; set; }
        public decimal SkipCstoreSaleandGstRefundVal { get; set; }
        public decimal TotalPOSVal { get; set; }
>>>>>>> .theirs
    }
}
