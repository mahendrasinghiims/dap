using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class EmployeePayment : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }
        [WebMethod]
        public static string GetEmployeePaymentReport(string isMonthly, string siteCode, string empId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.Daily : ReportTypeEnum.EmployeePaymentMonthlyReport;
            List<CashPayoutModel> lstCashPayout = report.GetEmployeePaymentReport(reportType,siteCode, empId, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstCashPayout);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetEmployeeDropdown()
        {
            List<CommonModel> lstEmp = new CommonProvider().GetEmployeesClockIn();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstEmp);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}