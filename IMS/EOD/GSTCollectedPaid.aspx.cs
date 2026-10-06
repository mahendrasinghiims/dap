using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace IMS.EOD
{
    public partial class GSTCollectedPaid : System.Web.UI.Page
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
        public static string GetGSTCollectedPaidReport(bool isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            EnsureProviders();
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
            EnsureProviders();
            List<SiteCompanyModel> result = report.GetSiteCompanyForDropdown();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(string companyName = "")
        {
            EnsureProviders();
            List<SiteCommonModel> result = !string.IsNullOrWhiteSpace(companyName)
                ? report.GetSiteByCompanyNameForDropdown(companyName)
                : new List<SiteCommonModel>();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetGSTCollectedPaidPeriodStatus(string siteCode, DateTime fromDate, DateTime toDate)
        {
            EnsureProviders();
            GSTCollectedPaidEntryModel overlapping = gstCollectedPaidEntry.GetOverlappingSubmittedEntry(siteCode, fromDate, toDate);
            GSTCollectedPaidPeriodStatusModel status = new GSTCollectedPaidPeriodStatusModel
            {
                ID = overlapping.ID,
                HasOverlap = overlapping.ID > 0,
                IsSubmitted = overlapping.IsSubmitted,
                SavedFromDate = overlapping.ID > 0 ? overlapping.FromDate.ToString("dd-MMM-yyyy") : string.Empty,
                SavedToDate = overlapping.ID > 0 ? overlapping.ToDate.ToString("dd-MMM-yyyy") : string.Empty,
                Adjustment = overlapping.Adjustment
            };

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(status);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetGSTCollectedPaidEntryById(decimal id)
        {
            EnsureProviders();
            GSTCollectedPaidEntryModel result = gstCollectedPaidEntry.GetEntryById(id);
            if (result != null && result.ID > 0)
            {
                // Refresh Total Sales / Invoice Amount / GST bases from live report;
                // keep saved adjustments.
                ApplyReportValuesFromDatabase(result);
            }
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string SaveUpdateGSTCollectedPaidEntry(GSTCollectedPaidEntryModel model)
        {
            EnsureProviders();
            bool isSuperAdmin = IsSuperAdmin();
            string resolveError = ResolveExistingEntry(model, isSuperAdmin);
            if (!string.IsNullOrEmpty(resolveError))
            {
                return resolveError;
            }

            ApplyReportValuesFromDatabase(model);

            model.InitiateBy = Convert.ToString(HttpContext.Current.Session["EId"]);
            model.IsSubmitted = true;
            string result = gstCollectedPaidEntry.SaveUpdateRecord(model);

            if (result == "4")
            {
                return "Data is already saved for this site and date range. Duplicate records are not allowed.";
            }

            // Return saved ID so UI can lock against the persisted entry
            var responsePayload = new
            {
                Result = result,
                ID = model.ID
            };
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(responsePayload);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        private static void EnsureProviders()
        {
            if (report == null)
                report = new ReportsProvider();
            if (gstCollectedPaidEntry == null)
                gstCollectedPaidEntry = new GSTCollectedPaidProvider();
        }

        private static string ResolveExistingEntry(GSTCollectedPaidEntryModel model, bool isSuperAdmin)
        {
            if (model.ID > 0)
            {
                GSTCollectedPaidEntryModel existing = gstCollectedPaidEntry.GetEntryById(model.ID);
                if (existing.ID > 0 && existing.IsSubmitted && !isSuperAdmin)
                {
                    return "This period has already been submitted and cannot be changed. Please select a different date range.";
                }

                return null;
            }

            decimal exactId = gstCollectedPaidEntry.GetEntryId(model.SiteCode, model.FromDate, model.ToDate);
            if (exactId > 0)
            {
                GSTCollectedPaidEntryModel existing = gstCollectedPaidEntry.GetEntryById(exactId);
                if (existing.ID > 0 && existing.IsSubmitted && !isSuperAdmin)
                {
                    return string.Format(
                        "Data is already saved for this site from {0} to {1}. Duplicate records are not allowed.",
                        existing.FromDate.ToString("dd-MMM-yyyy"),
                        existing.ToDate.ToString("dd-MMM-yyyy"));
                }

                model.ID = exactId;
                return null;
            }

            GSTCollectedPaidEntryModel overlapping = gstCollectedPaidEntry.GetOverlappingSubmittedEntry(
                model.SiteCode, model.FromDate, model.ToDate);

            if (overlapping.ID > 0)
            {
                if (!isSuperAdmin)
                {
                    return string.Format(
                        "Data is already saved for this site from {0} to {1}. Overlapping date ranges cannot be saved again.",
                        overlapping.FromDate.ToString("dd-MMM-yyyy"),
                        overlapping.ToDate.ToString("dd-MMM-yyyy"));
                }

                model.ID = overlapping.ID;
                model.FromDate = overlapping.FromDate;
                model.ToDate = overlapping.ToDate;
                model.MonthNo = overlapping.MonthNo;
                model.MonthName = overlapping.MonthName;
                model.IsMonthly = overlapping.IsMonthly;
            }

            return null;
        }

        private static bool IsSuperAdmin()
        {
            return Convert.ToString(HttpContext.Current.Session["mRoleID"]) == "8";
        }

        private static void ApplyReportValuesFromDatabase(GSTCollectedPaidEntryModel model)
        {
            // Keep editable Total GST Paid from form / saved row
            decimal preservedNetGstPaid = model.NetGstPayable;

            ReportTypeEnum reportType = model.IsMonthly
                ? ReportTypeEnum.GSTCollectedPaidMonthlyReport
                : ReportTypeEnum.GSTCollectedPaidDailyReport;

            List<GSTCollectedPaidReportModel> reportData = report.GetGSTCollectedPaidReport(
                reportType,
                model.SiteCode,
                model.FromDate,
                model.ToDate);

            if (reportData == null || reportData.Count == 0)
            {
                return;
            }

            // Prefer consolidated totals when multiple sites; otherwise sum site rows only (skip consolidated to avoid double-count)
            List<GSTCollectedPaidReportModel> source = reportData.Where(x => x.IsConsolidated).ToList();
            if (source.Count == 0)
            {
                source = reportData.Where(x => !x.IsConsolidated).ToList();
            }

            if (source.Count == 0)
            {
                return;
            }

            model.TotalSales = source.Sum(x => x.TotalSales);
            model.SalesGstCollected = source.Sum(x => x.SalesGstCollected);
            model.PdiGstCollectedReceived = source.Sum(x => x.PdiGstCollectedReceived);
            model.OtherGstReceived = source.Sum(x => x.OtherGstReceived);
            model.TotalGstReceived = source.Sum(x => x.TotalGstReceived);
            model.TotalInvoiceAmount = source.Sum(x => x.TotalInvoiceAmount);

            decimal invoiceAdj = model.InvoiceGstAdjusted;
            decimal pdiAdj = model.PdiGstAdjusted;
            decimal otherAdj = model.OtherGstAdjusted;

            model.InvoiceGstPaid = source.Sum(x => x.InvoiceGstPaid) + invoiceAdj;
            model.PdiGstPaid = source.Sum(x => x.PdiGstPaid) + pdiAdj;
            model.OtherGstPaid = source.Sum(x => x.OtherGstPaid) + otherAdj;
            model.InvoiceGstAdjusted = invoiceAdj;
            model.PdiGstAdjusted = pdiAdj;
            model.OtherGstAdjusted = otherAdj;
            model.Adjustment = invoiceAdj + pdiAdj + otherAdj;
            model.TotalGstPaid = model.InvoiceGstPaid + model.PdiGstPaid + model.OtherGstPaid;
            // Total GST Paid (NetGstPayable) is editable on the form — keep posted/saved value
            if (preservedNetGstPaid != 0M)
                model.NetGstPayable = preservedNetGstPaid;
            else
                model.NetGstPayable = model.NetGstPayable;
            model.TotalGstPayable = model.TotalGstReceived - model.NetGstPayable;
        }
    }
}
