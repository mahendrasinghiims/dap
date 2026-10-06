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
    public partial class GSTCollectedPaidEntryReport : System.Web.UI.Page
    {
        static IReport report;
        static IGSTCollectedPaidEntry gstCollectedPaidEntry;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] == null)
            {
                Response.Redirect("../Default.aspx");
                return;
            }

            report = new ReportsProvider();
            gstCollectedPaidEntry = new GSTCollectedPaidProvider();
        }

        [WebMethod]
        public static string GetCurrentMonthDateRange()
        {
            DateTime currentDate = DateTime.Today;
            DateTime firstDateOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            DateTime lastDateOfMonth = firstDateOfMonth.AddMonths(1).AddDays(-1);

            var dateRange = new
            {
                FirstDate = firstDateOfMonth.ToString("dd-MMM-yyyy"),
                LastDate = lastDateOfMonth.ToString("dd-MMM-yyyy")
            };

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            return serializer.Serialize(dateRange);
        }

        [WebMethod]
        public static string GetGSTCollectedPaidSavedReport(string companyName = "", string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            DateTime start = fromDate ?? DateTime.Today;
            DateTime end = toDate ?? DateTime.Today;
            GSTCollectedPaidSavedReportModel result = gstCollectedPaidEntry.GetSavedReport(
                companyName ?? string.Empty,
                siteCode ?? string.Empty,
                start,
                end);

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
    }
}
