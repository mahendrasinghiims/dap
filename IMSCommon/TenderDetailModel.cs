using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class TenderDetailModel
    {
        public decimal TenderId { get; set; }
        public string SiteCode { get; set; }
        public string TenderDocNo { get; set; }
        public string StrSessionDate { get; set; }
        public DateTime SaleDocDate { get; set; }
        public decimal CStoreSale { get; set; }
        public decimal TobaccoSale { get; set; }
        public decimal ScratchandWin { get; set; }
        public decimal MilkSale { get; set; }
        public decimal WWFSale { get; set; }
        public decimal PhoneCardSale { get; set; }
        public decimal GiftCardSale { get; set; }
        public decimal ActivationFee { get; set; }
        public decimal OtherSale { get; set; }
        public decimal TotalOfCategoriesSale { get; set; }
        public decimal DifferenceOfCategory { get; set; }
        public decimal MerchandiseSale { get; set; }
        public decimal FuelSale { get; set; }
        public decimal Tax { get; set; }
        public decimal ContainerDeposit { get; set; }
        public decimal TotalOfSaleandTax { get; set; }
        public decimal AirmileCash { get; set; }
        public decimal AirmileCollector { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal LotteryWinner { get; set; }
        public decimal Cash { get; set; }
        public decimal UberEats { get; set; }
        public decimal Payout { get; set; }
        public decimal SafeDrop { get; set; }
        public string DEOComment { get; set; }
        public string InitiateBy { get; set; }
        public decimal OnlineLottoSale { get; set; }
        public decimal Discount { get; set; }
        public decimal GiftCardActivationFee { get; set; }
        public decimal TotalOfTender { get; set; }
        public decimal Shortage { get; set; }
        public string App1 { get; set; }
        public string App2 { get; set; }
        public string App3 { get; set; }
        public int Status { get; set; }
        public decimal CigaretteSales { get; set; }
        public decimal CarWash { get; set; }
        public decimal BottleDepositSkipSale { get; set; }
        public decimal SkipDishesSale { get; set; }
        public decimal PhoneCardActivationFeesSale { get; set; }
        public decimal TotalFuelSale { get; set; }
        public decimal TotalFuelVolume { get; set; }

        public decimal TotalPOS { get; set; }
        public decimal Coupons { get; set; }
        public DateTime InitiateDate { get; set; }
        public DateTime ApprovedDate { get; set; }
        public decimal GSTCollected { get; set; }
        public decimal PSTCollected { get; set; }
        public decimal PDIvsCStoreSale { get; set; }
        public decimal TotalNonCash { get; set; }
        public decimal TotalOnlineSale { get; set; }
        public decimal MiscChargesDep { get; set; }
        public decimal TotalCStoreSale { get; set; }
        public bool IsApproved { get; set; }
        public string SiteName { get; set; }
        public decimal SumOfPSTCollected { get; set; }
        public string StrDate { get; set; }
        public string MonthName { get; set; }
        public int MonthNumber { get; set; }
        public decimal MilkSalel { get; set; }
        
    }
}
