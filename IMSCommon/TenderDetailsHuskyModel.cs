using System;

namespace IMSCommon
{
    public class TenderDetailsHuskyModel
    {
        public decimal HuskyTenderID { get; set; }
        public string TenderDocNo { get; set; }
        public string StrSessionDate { get; set; }
        public DateTime SaleDocDate { get; set; }
        public decimal TotalSale { get; set; }
        public decimal Code100MotorFuelSale { get; set; }
        public decimal Code2CigaretteSale { get; set; }
        public decimal CStoreSale { get; set; }
        public decimal Code3TobaccoSale { get; set; }
        public decimal Code27LottoSale { get; set; }
        public decimal Code32PhonePrepaidCards { get; set; }
        public decimal Code34FinancialCards { get; set; }
        public decimal Code89DepositEnvironment { get; set; }
        public decimal GSTCollected { get; set; }
        public decimal GSTonVape { get; set; }
        public decimal PSTCollected { get; set; }
        public decimal VapePST { get; set; }
        public decimal GSTHSTFuel { get; set; }
        public decimal MerchandiseSale { get; set; }
        public decimal FuelVolumeLitres { get; set; }
        public decimal CreditPaymentTypeTotal { get; set; }
        public decimal HuskyRewards { get; set; }
        public decimal TotalPOS { get; set; }
        public decimal FuelSaleSettlement { get; set; }
        public decimal FuelCommissionIncludingGST { get; set; }
        public decimal RentAdjustment { get; set; }
        public decimal RentAdjustmentGST { get; set; }
        public decimal DebitCardPaid { get; set; }
        public decimal OtherCredits { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal Status { get; set; }
        public decimal EFTNotification { get; set; }
        public decimal TotalDailyCredits { get; set; }
        public decimal DifferenceFuelSale { get; set; }
        public decimal DifferencePOS { get; set; }
        public decimal DifferenceEFTNotifications { get; set; }
        public decimal NetRent { get; set; }
        public decimal GSTPaidOnRent { get; set; }
        public decimal NetFuelCommission { get; set; }
        public decimal GSTReceivedOnFuelCommission { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal Settlement { get; set; }
        public decimal SettlementDifference { get; set; }
        public string DEOComment { get; set; }
        public string InitiateBy { get; set; }
        public DateTime InitiateDate { get; set; }
        public DateTime ApprovedDate { get; set; }
    }
}
