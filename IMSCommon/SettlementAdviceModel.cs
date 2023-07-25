using System;

namespace IMSCommon
{
    public class SettlementAdviceModel
    {
        public decimal SettleAdviceId { get; set; }
        public decimal SNo { get; set; }
        public string SettlementId { get; set; }
        public DateTime SettlementDate { get; set; }
        public decimal DailyStoreRentIncludingGst { get; set; }
        public decimal ActualCommission { get; set; }
        public decimal CardsReimbursements { get; set; }
        public decimal ActualSettlement { get; set; }
        public decimal FairShare { get; set; }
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
        public string StrStatus { get; set; }
        public DateTime PrintDate { get; set; }
        public string Site { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal AirMiles { get; set; }
        public decimal TotalCrDr { get; set; }
        public decimal TotalSettlement { get; set; }
        public string CompId { get; set; }
        public string SiteId { get; set; }
    }
}
