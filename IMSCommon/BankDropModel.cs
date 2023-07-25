using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class BankDropModel
    {
        /// <summary>
        /// Class Constructor
        /// </summary>
        public BankDropModel()
        {
            CashDetailList = new List<BankDropDetailModel>();
            ChequeDetailList = new List<BankDropDetailModel>();

        }
        // Public Properties
        public List<BankDropDetailModel> CashDetailList { get; set; }
        public List<BankDropDetailModel> ChequeDetailList { get; set; }
        public decimal BankDropId { get; set; }
        public decimal SNo { get; set; }
        public string SaleDocId { get; set; }
        public DateTime SaleDocDate { get; set; }
        public string StrSaleDocDate { get; set; }
        public string Bank { get; set; }
        public string Particular { get; set; }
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
        public string CompId { get; set; }
        public string SiteId { get; set; }
        public decimal CashPaidToEmp { get; set; }
        public string CashPaidToEmpNm { get; set; }
        public decimal ActualBankDropAmount { get; set; }

        public decimal CashAmount { get; set; }
        public decimal ChequeAmount { get; set; }
        public bool IsApproved { get; set; }
    }
}
