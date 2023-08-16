using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class CarsWashModel
    {
        public int Id { get; set; }
        public decimal ItemSalePos { get; set; }
        public decimal GSTCollected { get; set; }
        public decimal TotalSalePos { get; set; }
        public decimal TotalPos { get; set; }
        public decimal TapWashPayment { get; set; }
        public decimal CanadianCash { get; set; }
        public decimal Diff { get; set; }
        public decimal AutomativeProdOther { get; set; }
        public decimal GSTOnAutomative { get; set; }
        public decimal TapWash { get; set; }
        public decimal OneMinCarWash { get; set; }
        public decimal GSTOnOneMinCarWash { get; set; }
        public decimal Total { get; set; }
        public decimal SaleDiff { get; set; }
        public decimal DummyCoinSold { get; set; }
        public decimal CarWashMoneyCoins { get; set; }
        public decimal DummyCoins { get; set; }
        public decimal TotalCoins { get; set; }
        public decimal CashDiff { get; set; }
        public string SiteCode { get; set; }
        public DateTime? Date { get; set; }
        public decimal AccupumpTapWash { get; set; }
        public decimal AccupumpCashIncomeIncludeDummy { get; set; }
        public decimal DiffCashAccuVSActual { get; set; }
        public decimal CarwasRentPDI { get; set; }
        public decimal CarwashRentCalculation { get; set; }
        public decimal CarwashDiffLast { get; set; }
        public decimal TotalCarWashSale { get; set; }
        public string StrDate { get; set; }
        public string SiteName { get; set; }
        public string InitiateBy { get; set; }
        public bool IsApproved { get; set; }
    }
}
