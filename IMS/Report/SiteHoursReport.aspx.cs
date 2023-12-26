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

namespace IMS.Report
{
    public partial class SiteHoursReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }
        [WebMethod]
        public static string GetTimesheetReport(string siteCode, int year, int month, string empId = "")
        {
            TimesheetReportModel timesheetReport = report.GetSiteHoursReport(siteCode, year, month, empId);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000; // Set to a larger value
            string jsonData = serializer.Serialize(timesheetReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetEmployeeForDropdown(int companyName = 0, string siteCode = "")
        {
            List<EmployeeModelDropdown> result = report.GetEmployeeFromClockin(companyName, siteCode);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}