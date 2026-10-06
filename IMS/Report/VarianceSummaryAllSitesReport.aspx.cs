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
    public partial class VarianceSummaryAllSitesReport : System.Web.UI.Page
    {
        static IReport report;

        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
            // Ensure shared builder can use the same provider instance
            VarianceSummaryReport.EnsureReportProvider(report);
        }

        [WebMethod]
        public static string GetVarianceSummaryAllSitesReport(int companyId, string fromDate, string toDate)
        {
            var rows = new List<VarianceSummaryReportModel>();

            if (companyId <= 0)
                return Serialize(rows);

            if (!TryParseUiDate(fromDate, out DateTime startDt) || !TryParseUiDate(toDate, out DateTime endDt))
                return Serialize(rows);

            startDt = startDt.Date;
            endDt = endDt.Date;
            if (endDt < startDt)
                return Serialize(rows);

            if (report == null)
                report = new ReportsProvider();
            VarianceSummaryReport.EnsureReportProvider(report);

            List<SiteCommonModel> sites = report.GetSiteByCompanyId(companyId) ?? new List<SiteCommonModel>();
            foreach (SiteCommonModel site in sites.OrderBy(s => s.SiteName))
            {
                string siteCode = !string.IsNullOrWhiteSpace(site.SiteId)
                    ? site.SiteId
                    : (site.SiteCode ?? string.Empty);
                if (string.IsNullOrWhiteSpace(siteCode))
                    continue;

                string siteName = site.SiteName ?? siteCode;
                List<VarianceSummaryReportModel> siteRows =
                    VarianceSummaryReport.BuildVarianceSummaryRowsForSite(siteCode, siteName, startDt, endDt);
                if (siteRows != null && siteRows.Count > 0)
                    rows.AddRange(siteRows);
            }

            rows = rows
                .OrderBy(r => ParseSortDate(r.StrDate))
                .ThenBy(r => r.SiteName ?? string.Empty)
                .ToList();

            return Serialize(rows);
        }

        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            if (report == null)
                report = new ReportsProvider();
            List<SiteCompanyModel> result = report.GetSiteCompanyForDropdown();
            return Serialize(result);
        }

        private static DateTime ParseSortDate(string value)
        {
            if (TryParseUiDate(value, out DateTime dt))
                return dt;
            return DateTime.MinValue;
        }

        private static bool TryParseUiDate(string value, out DateTime dt)
        {
            dt = default;
            if (string.IsNullOrWhiteSpace(value)) return false;
            value = value.Trim();

            var formats = new[]
            {
                "dd-MMM-yyyy", "d-MMM-yyyy",
                "dd-M-yyyy", "d-M-yyyy",
                "yyyy-MM-dd"
            };

            return DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)
                   || DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)
                   || DateTime.TryParse(value, out dt);
        }

        private static string Serialize(object obj)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = 10000000 };
            string jsonData = serializer.Serialize(obj);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}
