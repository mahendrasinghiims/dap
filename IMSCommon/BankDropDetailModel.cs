using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    [Serializable]
    public class BankDropDetailModel
    {
        //Cheque Detail Properties
        public decimal BankDropChequeDetailId { get; set; }
        public decimal BankDropId { get; set; }
        public string SaleDocId { get; set; }
        public DateTime SaleDocDate { get; set; }
        public string BankName { get; set; }
        public string InvoiceNo { get; set; }
        public string ClaimNo { get; set; }
        public string ChequeNo { get; set; }
        public DateTime ChequeDate { get; set; }
        public decimal ChequeAmount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }

        public string StrChequeDate { get; set; }
        // Cash Detail Properties
        public decimal BankDropCashDetailId { get; set; }
        public decimal CashCAD { get; set; }
        public decimal CashUSD { get; set; }
        public decimal CashAmount { get; set; }
    }
}
