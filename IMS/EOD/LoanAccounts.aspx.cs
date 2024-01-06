using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class LoanAccounts : System.Web.UI.Page
    {
        static ILoanAccount loanAccount;
        protected void Page_Load(object sender, EventArgs e)
        {
            loanAccount = new LoanAccountProvider();
        }
        [WebMethod]
        public static string GetModeOfPayment()
        {
            List<LoanMOPModel> report = loanAccount.GetModeOfPayment();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(report);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string InsertLoanAccounts(LoanAccountModel model, List<LoanAccountDetailModel> lstLoanAccountDetailModel)
        {
            string xmldepartment = "<Departments>";

            foreach (var v in lstLoanAccountDetailModel)
            {
                xmldepartment += "<Department>" +
                    "<LoanAccountId>" + v.LoanAccountId + "</LoanAccountId>" +
                    "<ClientFirstName>" + v.ClientFirstName + "</ClientFirstName>" +
                    "<ClientLastName>" + v.ClientLastName + "</ClientLastName>" +
                    "<Education>" + v.Education + "</Education>" +
                    "<IELTS>" + v.IELTS + "</IELTS>" +
                    "<VisaType>" + v.VisaType + "</VisaType>" +
                    "<VisaScheme>" + v.VisaScheme + "</VisaScheme>" +
                    "<Charges>" + v.Charges + "</Charges>" +
                    "<FinalCharges>" + v.FinalCharges + "</FinalCharges>" +
                    "<ClientDiscount>" + v.ClientDiscount + "</ClientDiscount>" +
                    "<DocFileName>" + v.DocFileName + "</DocFileName>" +
                    "<PaymentDate>" + v.PaymentDate + "</PaymentDate>" +
                    "<PaymentAmount>" + v.PaymentAmount + "</PaymentAmount>" +
                    "<PaidTo>" + v.PaidTo + "</PaidTo>" +
                    "<MODId>" + v.MODId + "</MODId>" +
                    "<PaymentRemark>" + v.PaymentRemark + "</PaymentRemark>" +
                    "</Department>";
            }

            xmldepartment += "</Departments>";
            model.StrXML = xmldepartment;
            var result = loanAccount.InsertLoanAccounts(model);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

    }
}