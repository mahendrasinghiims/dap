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
    public partial class PSTCollectedPaidReport : System.Web.UI.Page
    {
        static IReport report;

        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }

        #region [Web Method - Get PST Collected and Paid Report]
        [WebMethod]
        public static string GetPSTCollectedPaidReport(bool isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly
                ? ReportTypeEnum.PSTCollectedPaidMonthlyReport
                : ReportTypeEnum.PSTCollectedPaidDailyReport;
            List<PSTCollectedPaidReportModel> result = report.GetPSTCollectedPaidReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Web Method - Get Company For Dropdown]
        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            List<SiteCompanyModel> result = report.GetSiteCompanyForDropdown();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Get Site By CompanyName For Dropdown]
        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(string companyName = "")
        {
            List<SiteCommonModel> result = !string.IsNullOrWhiteSpace(companyName)
                ? report.GetSiteByCompanyNameForDropdown(companyName)
                : new List<SiteCommonModel>();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
    }
}
