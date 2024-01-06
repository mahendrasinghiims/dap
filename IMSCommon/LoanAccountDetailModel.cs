using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class LoanAccountDetailModel
    {
        public decimal Id { get; set; }
        public decimal LoanAccountId { get; set; }
        public string ClientFirstName { get; set; }
        public string ClientLastName { get; set; }
        public string Education { get; set; }
        public string IELTS { get; set; }
        public string VisaType { get; set; }
        public string VisaScheme { get; set; }
        public decimal Charges { get; set; }
        public decimal FinalCharges { get; set; }
        public decimal ClientDiscount { get; set; }
        public string DocFileName { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal PaymentAmount { get; set; }
        public string PaidTo { get; set; }
        public int MODId { get; set; }
        public string PaymentRemark { get; set; }
        public string CreatedBy { get; set; }
    }
}
