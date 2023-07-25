using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class CSStoreModel
    {
        public decimal CSStoreId { get; set; }
        public string SaleDocId { get; set; }
        public string SaleDate { get; set; }
        public DateTime SaleDocDate { get; set; }
        public decimal TotalMerchantdiser { get; set; }
        public decimal TotalFuelSale { get; set; }
        public decimal MilkSale { get; set; }
        public decimal TobaccoSale { get; set; }
        public decimal LottoSale { get; set; }
        public decimal WWF { get; set; }
        public decimal OtherSale { get; set; }
        public decimal TotalAllCategory { get; set; }
        public decimal CStoreSale { get; set; }
        public decimal MerchntdiseSale { get; set; }
        public decimal FuelSale { get; set; }
        public decimal CategorySale { get; set; }
        public decimal DifferenceSale { get; set; }
        public string InitiateBy { get; set; }
        public DateTime InitiateDate { get; set; }
        public string InitiateComment { get; set; }
        public string App1 { get; set; }
        public DateTime App1Date { get; set; }
        public string App1Comment { get; set; }
        public string App2 { get; set; }
        public DateTime App2Date { get; set; }
        public string App2Comment { get; set; }
        public string App3 { get; set; }
        public DateTime App3Date { get; set; }
        public string App3Comment { get; set; }
        public string App4 { get; set; }
        public DateTime App4Date { get; set; }
        public string App4Comment { get; set; }
        public string App5 { get; set; }
        public DateTime App5Date { get; set; }
        public string App5Comment { get; set; }
        public string PrintComment { get; set; }
        public int Status { get; set; }
        public DateTime PrintDate { get; set; }
        public decimal Discounts { get; set; }
        public decimal Tax { get; set; }
        public decimal ContainerDeposits { get; set; }
        public decimal AirMilesCash { get; set; }
        public decimal AirMilesCollector { get; set; }
        public decimal Cash { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public decimal LotteryWinner { get; set; }
        public decimal AirMilesCashPO { get; set; }
        public decimal AirMilesCollectorPO { get; set; }
        public decimal CashPO { get; set; }
        public decimal CreditPO { get; set; }
        public decimal DebitPO { get; set; }
        public decimal LotteryWinnerPO { get; set; }
        public decimal AirMilesCashSDrop { get; set; }
        public decimal AirMilesCollectorSDrop { get; set; }
        public decimal CashSDrop { get; set; }
        public decimal CreditSDrop { get; set; }
        public decimal DebitSDrop { get; set; }
        public decimal LotteryWinnerSDrop { get; set; }
        public decimal OverShort { get; set; }
        public string CompId { get; set; }
        public string SiteId { get; set; }
        public decimal SSVRConsolidateFileId { get; set; }
    }
}
