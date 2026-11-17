using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace IMS.Report
{
    public partial class SitePnLReport : System.Web.UI.Page
    {
        static IReport report;

        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }

        [WebMethod]
        public static string GetPnlReport(string siteCode, string fromDate, string toDate)
        {
            EnsureReport();
            List<string> siteCodes = (siteCode ?? string.Empty)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .Distinct()
                .ToList();

            var sections = new List<SitePnLSectionModel>();
            DateTime fromDt;
            DateTime toDt;
            if (!TryParseReportDate(fromDate, out fromDt) || !TryParseReportDate(toDate, out toDt))
            {
                JavaScriptSerializer emptySerializer = new JavaScriptSerializer();
                emptySerializer.MaxJsonLength = 5000000;
                return emptySerializer.Serialize(sections);
            }

            if (fromDt.Date > toDt.Date)
            {
                DateTime swap = fromDt;
                fromDt = toDt;
                toDt = swap;
            }

            foreach (string code in siteCodes)
            {
                List<PnlReport> rows = report.GetSitePnLReport(code, fromDt.Date, toDt.Date) ?? new List<PnlReport>();
                string siteName = rows
                    .Select(r => r.SiteName)
                    .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n));
                if (string.IsNullOrWhiteSpace(siteName))
                    siteName = code;

                foreach (PnlReport row in rows)
                {
                    if (string.IsNullOrWhiteSpace(row.SiteName))
                        row.SiteName = siteName;
                }

                sections.Add(new SitePnLSectionModel
                {
                    IsConsolidated = false,
                    SiteCode = code,
                    SiteName = siteName,
                    Rows = rows
                });
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = 5000000;
            string jsonData = serializer.Serialize(sections);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            EnsureReport();
            List<SiteCompanyModel> result = report.GetSiteCompanyForDropdown();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(string companyName)
        {
            EnsureReport();
            List<SiteCommonModel> result = report.GetSiteByCompanyNameForDropdown(companyName ?? string.Empty);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        private static void EnsureReport()
        {
            if (report == null)
                report = new ReportsProvider();
        }

        private static bool TryParseReportDate(string value, out DateTime parsed)
        {
            parsed = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string[] formats = { "dd-MMM-yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "M/d/yyyy", "MM/dd/yyyy" };
            return DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed)
                || DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed);
        }
    }
}
