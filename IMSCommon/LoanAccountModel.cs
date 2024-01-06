using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class LoanAccountModel
    {
        List<LoanAccountDetailModel> lstLoanAccountDetailModel = new List<LoanAccountDetailModel>();
        public decimal Id { get; set; }
        public string ConsultantName { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalTotal { get; set; }
        public string LoanAccountRemark { get; set; }
        public string CreatedBy { get; set; }
        public string AccountId { get; set; }
        public string StrXML { get; set; }
        public DateTime TransactionDate { get; set; }
        public string SiteCode { get; set; }
        public List<LoanAccountDetailModel> LstLoanAccountDetailModel { get => lstLoanAccountDetailModel; set => lstLoanAccountDetailModel = value; }
    }
    public class LoanMOPModel
    {
        public int ID { get; set; }
        public string MOP { get; set; }
    }
    public class ResultSet
    {
        public int Success { get; set; }
    }
}
