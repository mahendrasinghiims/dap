using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class GSTPayableModel
    {
        public decimal ID { get; set; }
        public string CompanyName { get; set; }
        public string   MonthName { get; set; }
        public int MonthNo { get; set; }
        public decimal TotalGSTPaid { get; set; }
        public decimal TotalGSTReceived { get; set; }
        public decimal   TotalGSTPayable { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public bool IsQuaterly { get; set; }
        public string QuarterName { get; set; }
        public bool IsPenality { get; set; }
        public decimal PenalityAmount { get; set; }
        public decimal PenalityAmountPaid { get; set; }
        public string   GSTFileName { get; set; }
        public string Remarks { get; set; }
    }
}
