using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    [Serializable]
   public class SettlementVoucherDetailModel
    {
        public int Indexing { get; set; }
        public decimal SettlementAdviceId { get; set; }
        public string SettlementVoucherCode { get; set; }
        public string StrDate { get; set; }
        public DateTime VoucherDate { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public decimal DailyStoreRentIncludingGST { get; set; }
        public decimal GSTPaidOnRent { get; set; }
        public decimal NetRent { get; set; }
        public decimal ActualCommision { get; set; }
        public decimal FuelComExcludingGST { get; set; }
        public decimal RecGSTOnFuel { get; set; }
        public decimal TotalFuelCommission { get; set; }
        public decimal CommisionDiff { get; set; }
        public decimal CardsReimbursement { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal TotalCrDr { get; set; }
        public decimal DiffCrDr { get; set; }
        public decimal ActualSettlement { get; set; }
        public decimal TotalSettlement { get; set; }
        public decimal FinalSettlement { get; set; }
        public decimal DiffSettlements { get; set; }
        public decimal FairShare { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal FoodOtherCredits { get; set; }
        public bool IsSubmitted { get; set; }
        public string EmployeeId { get; set; }
        public string InitiatorComment { get; set; }
        public decimal RunningDiff { get; set; }
        public decimal SettlementVoucherDetailID { get; set; }
    }
}
