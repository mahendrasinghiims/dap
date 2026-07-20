using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace IMS.Report
{
    public partial class GSTCollectedPaidReport : System.Web.UI.Page
    {
        static IReport report;

        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }

        [WebMethod]
        public static string GetGSTCollectedPaidReport(bool isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly
                ? ReportTypeEnum.GSTCollectedPaidMonthlyReport
                : ReportTypeEnum.GSTCollectedPaidDailyReport;
            List<GSTCollectedPaidReportModel> result = report.GetGSTCollectedPaidReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            List<SiteCompanyModel> result = report.GetSiteCompanyForDropdown();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(string companyName)
        {
            List<SiteCommonModel> result = companyName!="" ? report.GetSiteByCompanyNameForDropdown(companyName) : new List<SiteCommonModel>();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}
