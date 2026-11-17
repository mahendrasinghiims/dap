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
    public partial class PSTCollectedPaid : System.Web.UI.Page
    {
        static IReport report;
        static IPSTCollectedPaidEntry pstCollectedPaidEntry;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] == null)
            {
                Response.Redirect("../Default.aspx");
                return;
            }

            report = new ReportsProvider();
            pstCollectedPaidEntry = new PSTCollectedPaidProvider();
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
        public static string GetPSTCollectedPaidReport(bool isMonthly, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null)
        {
            EnsureProviders();
            ReportTypeEnum reportType = isMonthly
                ? ReportTypeEnum.PSTCollectedPaidMonthlyReport
                : ReportTypeEnum.PSTCollectedPaidDailyReport;
            List<PSTCollectedPaidReportModel> result = report.GetPSTCollectedPaidReport(reportType, siteCode, fromDate, toDate);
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
        public static string GetPSTCollectedPaidPeriodStatus(string siteCode, DateTime fromDate, DateTime toDate)
        {
            EnsureProviders();
            PSTCollectedPaidEntryModel overlapping = pstCollectedPaidEntry.GetOverlappingSubmittedEntry(siteCode, fromDate, toDate);
            PSTCollectedPaidPeriodStatusModel status = new PSTCollectedPaidPeriodStatusModel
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
        public static string GetPSTCollectedPaidEntryById(decimal id)
        {
            EnsureProviders();
            PSTCollectedPaidEntryModel result = pstCollectedPaidEntry.GetEntryById(id);
            if (result != null && result.ID > 0)
            {
                // Refresh Total Sales / Invoice Amount / PST bases from live report;
                // keep saved adjustments.
                ApplyReportValuesFromDatabase(result);
            }
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string SaveUpdatePSTCollectedPaidEntry(PSTCollectedPaidEntryModel model)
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
            string result = pstCollectedPaidEntry.SaveUpdateRecord(model);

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
            if (pstCollectedPaidEntry == null)
                pstCollectedPaidEntry = new PSTCollectedPaidProvider();
        }

        private static string ResolveExistingEntry(PSTCollectedPaidEntryModel model, bool isSuperAdmin)
        {
            if (model.ID > 0)
            {
                PSTCollectedPaidEntryModel existing = pstCollectedPaidEntry.GetEntryById(model.ID);
                if (existing.ID > 0 && existing.IsSubmitted && !isSuperAdmin)
                {
                    return "This period has already been submitted and cannot be changed. Please select a different date range.";
                }

                return null;
            }

            decimal exactId = pstCollectedPaidEntry.GetEntryId(model.SiteCode, model.FromDate, model.ToDate);
            if (exactId > 0)
            {
                PSTCollectedPaidEntryModel existing = pstCollectedPaidEntry.GetEntryById(exactId);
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

            PSTCollectedPaidEntryModel overlapping = pstCollectedPaidEntry.GetOverlappingSubmittedEntry(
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

        private static void ApplyReportValuesFromDatabase(PSTCollectedPaidEntryModel model)
        {
            // Keep editable Total PST Paid from form / saved row
            decimal preservedNetPstPaid = model.NetPstPayable;

            ReportTypeEnum reportType = model.IsMonthly
                ? ReportTypeEnum.PSTCollectedPaidMonthlyReport
                : ReportTypeEnum.PSTCollectedPaidDailyReport;

            List<PSTCollectedPaidReportModel> reportData = report.GetPSTCollectedPaidReport(
                reportType,
                model.SiteCode,
                model.FromDate,
                model.ToDate);

            if (reportData == null || reportData.Count == 0)
            {
                return;
            }

            // Prefer consolidated totals when multiple sites; otherwise sum site rows only (skip consolidated to avoid double-count)
            List<PSTCollectedPaidReportModel> source = reportData.Where(x => x.IsConsolidated).ToList();
            if (source.Count == 0)
            {
                source = reportData.Where(x => !x.IsConsolidated).ToList();
            }

            if (source.Count == 0)
            {
                return;
            }

            model.TotalSales = source.Sum(x => x.TotalSales);
            model.SalesPstCollected = source.Sum(x => x.SalesPstCollected);
            model.PdiPstCollectedReceived = source.Sum(x => x.PdiPstCollectedReceived);
            model.OtherPstReceived = source.Sum(x => x.OtherPstReceived);
            // Entry screen is (2+3+4): Sales + PDI + Other. The report total is Sales + Other only.
            model.TotalPstReceived = model.SalesPstCollected + model.PdiPstCollectedReceived + model.OtherPstReceived;
            model.TotalInvoiceAmount = source.Sum(x => x.TotalInvoiceAmount);

            decimal invoiceAdj = model.InvoicePstAdjusted;
            decimal pdiAdj = model.PdiPstAdjusted;
            decimal otherAdj = model.OtherPstAdjusted;

            model.InvoicePstPaid = source.Sum(x => x.InvoicePstPaid) + invoiceAdj;
            model.PdiPstPaid = source.Sum(x => x.PdiPstPaid) + pdiAdj;
            model.OtherPstPaid = source.Sum(x => x.OtherPstPaid) + otherAdj;
            model.InvoicePstAdjusted = invoiceAdj;
            model.PdiPstAdjusted = pdiAdj;
            model.OtherPstAdjusted = otherAdj;
            model.Adjustment = invoiceAdj + pdiAdj + otherAdj;
            model.TotalPstPaid = model.InvoicePstPaid + model.PdiPstPaid + model.OtherPstPaid;
            // Total PST Paid (NetPstPayable) is editable on the form — keep posted/saved value
            if (preservedNetPstPaid != 0M)
                model.NetPstPayable = preservedNetPstPaid;
            else
                model.NetPstPayable = model.NetPstPayable;
            model.TotalPstPayable = model.TotalPstReceived - model.NetPstPayable;
        }
    }
}
