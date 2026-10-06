using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace IMS.Report
{
    public partial class VarianceSummaryReport : System.Web.UI.Page
    {
        static IReport report;
        private enum LinkContext
        {
            VarianceBackOffice,
            VarianceFrontOffice,
            InventoryBackOffice,
            InventoryFrontOffice,
            Milk,
            WWF
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }

        /// <summary>
        /// Allows other report pages to reuse BuildVarianceSummaryRowsForSite with a shared provider.
        /// </summary>
        public static void EnsureReportProvider(IReport reportProvider)
        {
            if (reportProvider != null)
                report = reportProvider;
            else if (report == null)
                report = new ReportsProvider();
        }

        [WebMethod]
        public static string GetVarianceSummaryReport(string siteCode, string fromDate, string toDate)
        {
            var rows = new List<VarianceSummaryReportModel>();

            if (!TryParseUiDate(fromDate, out DateTime startDt) || !TryParseUiDate(toDate, out DateTime endDt))
                return Serialize(rows);

            startDt = startDt.Date;
            endDt = endDt.Date;
            if (endDt < startDt) return Serialize(rows);

            if (report == null)
                report = new ReportsProvider();

            rows = BuildVarianceSummaryRowsForSite(siteCode, string.Empty, startDt, endDt);
            return Serialize(rows);
        }

        /// <summary>
        /// Builds variance summary rows for one site and date range (shared by single-site and all-sites reports).
        /// </summary>
        public static List<VarianceSummaryReportModel> BuildVarianceSummaryRowsForSite(string siteCode, string siteName, DateTime startDt, DateTime endDt)
        {
            var rows = new List<VarianceSummaryReportModel>();
            if (string.IsNullOrWhiteSpace(siteCode))
                return rows;

            if (report == null)
                report = new ReportsProvider();

            startDt = startDt.Date;
            endDt = endDt.Date;
            if (endDt < startDt) return rows;

            try
            {
                // Reuse existing report provider logic (same as existing report pages).
                var invBack = report.GetInventoryReport(ReportTypeEnum.InventoryDailyReport, siteCode, startDt, endDt, 0, 1, 0) ?? new List<InventoryReportModel>();
                var invFront = report.GetInventoryReport(ReportTypeEnum.InventoryDailyReport, siteCode, startDt, endDt, 0, 2, 0) ?? new List<InventoryReportModel>();
                var allInv = invBack.Concat(invFront).ToList();

                var settle = report.GetElectronicSettlementReport(ReportTypeEnum.ElectronicSettlementDailyReport, siteCode, startDt, endDt) ?? new List<TenderDetailParkModel>();

                var invBackByDate = GroupInventoryByDate(invBack);
                var invFrontByDate = GroupInventoryByDate(invFront);
                var allInvByDate = GroupInventoryByDate(allInv);
                var settleByDate = GroupSettlementByDate(settle);

                // Variance Back office: pull from the same sources as:
                // - PhysInventory/PhyInventoryTobaccoBackOfficeReport.aspx?CategoryId=4&SubCategortId=23
                // - PhysInventory/LottoBackReport.aspx
                var tobaccoBackByDate = GetTobaccoBackOfficeVarianceByDate(siteCode, startDt, endDt, categoryId: 4, subCategoryId: 27);
                var lottoBackByDate = GetLottoBackOfficeVarianceByDate(siteCode, startDt, endDt);

                // Variance Front office: pull from the same sources as:
                // - PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=23/26/27
                // - PhysInventory/E-CigrateReport.aspx?CategoryId=7
                // - PhysInventory/LottoFrontReport.aspx
                var tobaccoFrontByDate = MergeByDate(
                    GetTobaccoFrontOfficeVarianceByDate(siteCode, startDt, endDt, categoryId: 4, subCategoryId: 23, label: "Tobacco (Cigarette)"),
                    GetTobaccoFrontOfficeVarianceByDate(siteCode, startDt, endDt, categoryId: 4, subCategoryId: 26, label: "Tobacco (Chewing)"),
                    GetTobaccoFrontOfficeVarianceByDate(siteCode, startDt, endDt, categoryId: 4, subCategoryId: 27, label: "Tobacco (Cigars)")
                );
                var eCigFrontByDate = GetECigaretteFrontVarianceByDate(siteCode, startDt, endDt, categoryId: 7);
                var lottoFrontByDate = GetLottoFrontOfficeVarianceByDate(siteCode, startDt, endDt);

                // Bank Drop Variance: Get from BankReceiveReport (which returns daily entries when isMonthly=false)
                var bankDrops = report.GetBankReceiveReport(ReportTypeEnum.BankDropDailyReport, siteCode, startDt, endDt) ?? new List<BankReceiveReportModel>();
                var bankDropsByDate = bankDrops
                    .Where(x => !string.IsNullOrEmpty(x.StrTransactionDate))
                    .GroupBy(x =>
                    {
                        DateTime.TryParseExact(x.StrTransactionDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d);
                        return d.Date;
                    })
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.SumOfDifference));

                var lottoOnlineByDate = GetLottoOnlineVarianceByDate(siteCode, startDt, endDt);

                for (var dt = startDt; dt <= endDt; dt = dt.AddDays(1))
                {
                    invBackByDate.TryGetValue(dt, out var invBackDay);
                    invFrontByDate.TryGetValue(dt, out var invFrontDay);
                    allInvByDate.TryGetValue(dt, out var invAllDay);
                    settleByDate.TryGetValue(dt, out var settleDay);
                    tobaccoBackByDate.TryGetValue(dt, out var tobaccoBackDay);
                    lottoBackByDate.TryGetValue(dt, out var lottoBackDay);
                    tobaccoFrontByDate.TryGetValue(dt, out var tobaccoFrontDay);
                    eCigFrontByDate.TryGetValue(dt, out var eCigFrontDay);
                    lottoFrontByDate.TryGetValue(dt, out var lottoFrontDay);
                    bankDropsByDate.TryGetValue(dt, out var bankDropDiff);

                    var row = new VarianceSummaryReportModel
                    {
                        ReportName = "Variance Summary Report",
                        StrDate = dt.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture),
                        SiteName = siteName ?? string.Empty,
                        SiteCode = siteCode ?? string.Empty
                    };

                    var rowDateForLinks = dt; // always use the grid's first-column date for hyperlinks

                    // "Variance Report Back office" columns:
                    // Show ALL items (non-zero differences) from Tobacco Back office + Lotto Back office sources for that date.
                    var backCandidates = new List<InventoryReportModel>();
                    if (tobaccoBackDay != null) backCandidates.AddRange(tobaccoBackDay);
                    if (lottoBackDay != null) backCandidates.AddRange(lottoBackDay);
                    var backFmt = BuildCategoryWiseDisplay(backCandidates, x => x.Item, LinkContext.VarianceBackOffice, rowDateForLinks, siteCode);
                    row.VarianceBackOfficeCategoryName = backFmt.NamesHtml;
                    row.VarianceBackOfficeDifferenceText = backFmt.DiffsHtml;
                    row.VarianceBackOfficeDifference = backFmt.SumAbsDiff;

                    // "Variance Report Front office" columns:
                    // Show ALL items (non-zero differences) from Tobacco Front office + E-Cigarette + Lotto Front sources.
                    var frontCandidates = new List<InventoryReportModel>();
                    if (tobaccoFrontDay != null) frontCandidates.AddRange(tobaccoFrontDay);
                    if (eCigFrontDay != null) frontCandidates.AddRange(eCigFrontDay);
                    if (lottoFrontDay != null) frontCandidates.AddRange(lottoFrontDay);
                    var frontFmt = BuildCategoryWiseDisplay(frontCandidates, x => x.Item, LinkContext.VarianceFrontOffice, rowDateForLinks, siteCode);
                    row.VarianceFrontOfficeCategoryName = frontFmt.NamesHtml;
                    row.VarianceFrontOfficeDifferenceText = frontFmt.DiffsHtml;
                    row.VarianceFrontOfficeDifference = frontFmt.SumAbsDiff;

                    // "Inventory Report" columns: show ALL items (non-zero differences) for each stockpoint.
                    var invBackFmt = BuildCategoryWiseDisplay(invBackDay, x => x.Item, LinkContext.InventoryBackOffice, rowDateForLinks, siteCode);
                    row.InventoryBackOfficeItemName = invBackFmt.NamesHtml;
                    row.InventoryBackOfficeDifferenceText = invBackFmt.DiffsHtml;
                    row.InventoryBackOfficeDifference = invBackFmt.SumAbsDiff;

                    var invFrontFmt = BuildCategoryWiseDisplay(invFrontDay, x => x.Item, LinkContext.InventoryFrontOffice, rowDateForLinks, siteCode);
                    row.InventoryFrontOfficeItemName = invFrontFmt.NamesHtml;
                    row.InventoryFrontOfficeDifferenceText = invFrontFmt.DiffsHtml;
                    row.InventoryFrontOfficeDifference = invFrontFmt.SumAbsDiff;

                    // Milk / WWF (all stockpoints combined): show ALL items (non-zero differences) for that category.
                    var milkFmt = BuildCategoryWiseDisplay(
                        (invAllDay ?? new List<InventoryReportModel>()).Where(x => x != null && string.Equals(x.ItemCategoryName, "Milk", StringComparison.OrdinalIgnoreCase)),
                        x => x.Item,
                        LinkContext.Milk,
                        rowDateForLinks,
                        siteCode);
                    row.MilkItemName = milkFmt.NamesHtml;
                    row.MilkDifferenceText = milkFmt.DiffsHtml;
                    row.MilkDifference = milkFmt.SumAbsDiff;

                    var wwfFmt = BuildCategoryWiseDisplay(
                        (invAllDay ?? new List<InventoryReportModel>()).Where(x => x != null && string.Equals(x.ItemCategoryName, "WWF", StringComparison.OrdinalIgnoreCase)),
                        x => x.Item,
                        LinkContext.WWF,
                        rowDateForLinks,
                        siteCode);
                    row.WwfItemName = wwfFmt.NamesHtml;
                    row.WwfDifferenceText = wwfFmt.DiffsHtml;
                    row.WwfDifference = wwfFmt.SumAbsDiff;

                    // Electronic settlement: use the day record.
                    if (settleDay != null)
                    {
                        row.ElectronicDifferencePOS = settleDay.DifferencePOS;
                        row.ElectronicDifferenceSettlements = settleDay.DifferenceSettlements;
                        row.EftNotification = settleDay.DifferenceEFTNotifications;
                    }

                    // Bank drop + Lotto online
                    row.BankDropName = string.Empty;
                    row.BankDropDifference = Convert.ToDecimal(bankDropDiff);

                    lottoOnlineByDate.TryGetValue(dt, out var lottoOnlineDay);
                    row.LottoOnlineDifferenceSold = lottoOnlineDay.Sold;
                    row.LottoOnlineDifferencePayout = lottoOnlineDay.Payout;

                    // Final Sum of Difference: sum abs across the populated numeric diffs
                    row.SumOfDifference =
                        Math.Abs(row.VarianceBackOfficeDifference) +
                        Math.Abs(row.VarianceFrontOfficeDifference) +
                        Math.Abs(row.InventoryBackOfficeDifference) +
                        Math.Abs(row.InventoryFrontOfficeDifference) +
                        Math.Abs(row.MilkDifference) +
                        Math.Abs(row.WwfDifference) +
                        Math.Abs(row.EftNotification) + Math.Abs(row.ElectronicDifferencePOS) + Math.Abs(row.ElectronicDifferenceSettlements) +
                        Math.Abs(row.BankDropDifference) +
                        Math.Abs(row.LottoOnlineDifferenceSold) +
                        Math.Abs(row.LottoOnlineDifferencePayout);

                    rows.Add(row);
                }
            }
            catch
            {
                // return what we have (or empty list) without throwing to the client
            }

            return rows;
        }

        private class CategoryWiseDisplayResult
        {
            public string NamesHtml { get; set; } = string.Empty;
            public string DiffsHtml { get; set; } = string.Empty;
            public decimal SumAbsDiff { get; set; }
        }

        private static CategoryWiseDisplayResult BuildCategoryWiseDisplay(
            IEnumerable<InventoryReportModel> items,
            Func<InventoryReportModel, string> itemTextSelector,
            LinkContext linkContext,
            DateTime rowDateForLinks,
            string siteIdForLinks)
        {
            var result = new CategoryWiseDisplayResult();
            if (items == null) return result;

            var list = items
                .Where(x => x != null && x.DifferenceQuantity != 0)
                .OrderByDescending(x => Math.Abs(x.DifferenceQuantity))
                .ToList();

            if (list.Count == 0) return result;

            var names = new StringBuilder();
            var diffs = new StringBuilder();
            var inv = CultureInfo.InvariantCulture;

            // Category-wise output, but keep line-by-line alignment between the two columns.
            // We prefix each item with its category to avoid extra header rows (keeps alignment stable).
            foreach (var grp in list
                         .GroupBy(x => x.ItemCategoryName ?? string.Empty)
                         .OrderBy(g => g.Key))
            {
                var cat = string.IsNullOrWhiteSpace(grp.Key) ? "Other" : grp.Key;
                foreach (var it in grp
                             .OrderByDescending(x => Math.Abs(x.DifferenceQuantity))
                             .ThenBy(x => (itemTextSelector?.Invoke(x) ?? x.Item ?? string.Empty)))
                {
                    var itemText = itemTextSelector?.Invoke(it) ?? it.Item ?? string.Empty;
                    var url = TryGetLinkUrl(cat, linkContext, rowDateForLinks, siteIdForLinks);

                    names.Append("<div class='val-row'>")
                        .Append(string.IsNullOrWhiteSpace(url)
                            ? ""
                            : "<a target='_blank' href='" + HttpUtility.HtmlAttributeEncode(url) + "'>")
                        .Append(HttpUtility.HtmlEncode(cat))
                        .Append(" ")
                        .Append(HttpUtility.HtmlEncode(itemText))
                        .Append(string.IsNullOrWhiteSpace(url) ? "" : "</a>")
                        .Append("</div>");
                    diffs.Append("<div class='val-row")
                        .Append(it.DifferenceQuantity < 0 ? " diff-negative" : (it.DifferenceQuantity > 0 ? " diff-positive" : ""))
                        .Append("'")
                        .Append(it.DifferenceQuantity < 0
                            ? " style='color:red !important;font-weight:700;'"
                            : (it.DifferenceQuantity > 0 ? " style='color:green !important;font-weight:700;'" : ""))
                        .Append(">")
                        .Append(it.DifferenceQuantity.ToString("0.##", inv))
                        .Append("</div>");

                    result.SumAbsDiff += Math.Abs(it.DifferenceQuantity);
                }
            }

            result.NamesHtml = names.ToString();
            result.DiffsHtml = diffs.ToString();
            return result;
        }

        private static string TryGetLinkUrl(string categoryLabel, LinkContext ctx, DateTime rowDateForLinks, string siteIdForLinks)
        {
            categoryLabel = (categoryLabel ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(categoryLabel)) return string.Empty;

            var normalizedDate = rowDateForLinks.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);
            siteIdForLinks = (siteIdForLinks ?? string.Empty).Trim();

            // Variance report category links (tobacco subcategories, e-cig, lotto)
            if (ctx == LinkContext.VarianceBackOffice || ctx == LinkContext.VarianceFrontOffice)
            {
                // Lotto
                if (categoryLabel.IndexOf("Lotto", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var baseUrl = ctx == LinkContext.VarianceBackOffice
                        ? "../PhysInventory/LottoBackReport.aspx"
                        : "../PhysInventory/LottoFrontReport.aspx";
                    return AppendCommonQuery(baseUrl, normalizedDate, siteIdForLinks);
                }

                // E-Cigarette
                if (categoryLabel.IndexOf("E-Cigarette", StringComparison.OrdinalIgnoreCase) >= 0
                    || categoryLabel.IndexOf("E Cigarette", StringComparison.OrdinalIgnoreCase) >= 0
                    || categoryLabel.IndexOf("E-Cig", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    // User asked link like TobaccoBackOfficeReport with CategoryId=7&SubCategortId=0 (back)
                    var baseUrl = ctx == LinkContext.VarianceBackOffice
                        ? "../PhysInventory/PhyInventoryTobaccoBackOfficeReport.aspx?CategoryId=7&SubCategortId=0"
                        : "../PhysInventory/E-CigrateReport.aspx?CategoryId=7";
                    return AppendCommonQuery(baseUrl, normalizedDate, siteIdForLinks);
                }

                // Tobacco subcategories
                if (categoryLabel.IndexOf("Tobacco", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var subId = 0;
                    if (categoryLabel.IndexOf("Cigarette", StringComparison.OrdinalIgnoreCase) >= 0) subId = 23;
                    else if (categoryLabel.IndexOf("Chewing", StringComparison.OrdinalIgnoreCase) >= 0) subId = 26;
                    else if (categoryLabel.IndexOf("Cigars", StringComparison.OrdinalIgnoreCase) >= 0) subId = 27;
                    else if (categoryLabel.IndexOf("Singles", StringComparison.OrdinalIgnoreCase) >= 0) subId = 28;

                    if (subId > 0)
                    {
                        var baseUrl = ctx == LinkContext.VarianceBackOffice
                            ? $"../PhysInventory/PhyInventoryTobaccoBackOfficeReport.aspx?CategoryId=4&SubCategortId={subId}"
                            : $"../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId={subId}";
                        return AppendCommonQuery(baseUrl, normalizedDate, siteIdForLinks);
                    }

                    // Fallback generic tobacco pages
                    var fallback = ctx == LinkContext.VarianceBackOffice
                        ? "../PhysInventory/Physinventory_Tobacco_Backoff.aspx"
                        : "../PhysInventory/Physinventory_Tobacco_FontOffice.aspx";
                    return AppendCommonQuery(fallback, normalizedDate, siteIdForLinks);
                }
            }

            // Inventory / Milk / WWF links
            if (categoryLabel.Equals("Milk", StringComparison.OrdinalIgnoreCase) || ctx == LinkContext.Milk)
                return AppendCommonQuery("../PhysInventory/PhyInvMilk.aspx", normalizedDate, siteIdForLinks);
            if (categoryLabel.Equals("WWF", StringComparison.OrdinalIgnoreCase) || ctx == LinkContext.WWF)
                return AppendCommonQuery("../PhysInventory/PhyInvWWF.aspx", normalizedDate, siteIdForLinks);

            if (categoryLabel.Equals("Lotto", StringComparison.OrdinalIgnoreCase))
            {
                var baseUrl = (ctx == LinkContext.InventoryBackOffice)
                    ? "../PhysInventory/LottoBack_OffPhysicalInventory.aspx"
                    : "../PhysInventory/LottoFront_OffPhysicalInventory.aspx";
                return AppendCommonQuery(baseUrl, normalizedDate, siteIdForLinks);
            }
            if (categoryLabel.Equals("Tobacco", StringComparison.OrdinalIgnoreCase))
            {
                var baseUrl = (ctx == LinkContext.InventoryBackOffice)
                    ? "../PhysInventory/Physinventory_Tobacco_Backoff.aspx"
                    : "../PhysInventory/Physinventory_Tobacco_FontOffice.aspx";
                return AppendCommonQuery(baseUrl, normalizedDate, siteIdForLinks);
            }
            if (categoryLabel.Equals("E-Cigarette", StringComparison.OrdinalIgnoreCase) || categoryLabel.Equals("E Cigarette", StringComparison.OrdinalIgnoreCase))
            {
                var baseUrl = (ctx == LinkContext.InventoryBackOffice)
                    ? "../PhysInventory/E_CigBack_OffInventory.aspx"
                    : "../PhysInventory/E_CigFront_OffInventory.aspx";
                return AppendCommonQuery(baseUrl, normalizedDate, siteIdForLinks);
            }

            return string.Empty;
        }

        private static string AppendCommonQuery(string url, string date, string siteId)
        {
            if (string.IsNullOrWhiteSpace(url)) return string.Empty;

            var sep = url.Contains("?") ? "&" : "?";
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(date))
            {
                var encodedDate = HttpUtility.UrlEncode(date);
                // Add three common keys to maximize compatibility with existing pages.
                // Pages can choose to read FromDate/ToDate or EODDt.
                parts.Add("FromDate=" + encodedDate);
                parts.Add("ToDate=" + encodedDate);
                parts.Add("EODDt=" + encodedDate);
            }
            if (!string.IsNullOrWhiteSpace(siteId))
            {
                var encodedSite = HttpUtility.UrlEncode(siteId);
                parts.Add("SiteId=" + encodedSite);
                parts.Add("SId=" + encodedSite);
            }
            if (parts.Count == 0) return url;
            return url + sep + string.Join("&", parts);
        }

        private static Dictionary<DateTime, List<InventoryReportModel>> GetTobaccoBackOfficeVarianceByDate(
            string siteId,
            DateTime fromDate,
            DateTime toDate,
            int categoryId,
            int subCategoryId)
        {
            var dict = new Dictionary<DateTime, List<InventoryReportModel>>();
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["SwiftIMSPark"]?.ConnectionString;
                if (string.IsNullOrWhiteSpace(cs)) return dict;

                using (var con = new SqlConnection(cs))
                using (var cmd = new SqlCommand("EXEC usp_GetTobaccoBackReport @SiteId, @CategoryId, @SubCategoryId, @FromDate, @ToDate", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 480;
                    cmd.Parameters.AddWithValue("@SiteId", siteId ?? string.Empty);
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@SubCategoryId", subCategoryId);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@ToDate", toDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));

                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        con.Open();
                        da.Fill(dt);
                    }

                    foreach (DataRow r in dt.Rows)
                    {
                        var dateObj = r["TransactionDate"];
                        if (dateObj == null) continue;
                        if (!DateTime.TryParse(Convert.ToString(dateObj), out var trxDt)) continue;
                        trxDt = trxDt.Date;

                        var itemName = Convert.ToString(r["Item"]) ?? string.Empty;

                        decimal diff = 0;
                        var diffObj = r.Table.Columns.Contains("ItemDifferenceQuantityForDayBefore")
                            ? r["ItemDifferenceQuantityForDayBefore"]
                            : (r.Table.Columns.Contains("DifferenceQuantity") ? r["DifferenceQuantity"] : null);
                        if (diffObj != null) decimal.TryParse(Convert.ToString(diffObj), out diff);

                        var model = new InventoryReportModel
                        {
                            ItemCategoryName = "Tobacco (Cigarette)",
                            Item = itemName,
                            DifferenceQuantity = diff,
                            StrTransactionDate = trxDt.ToString("d-MMM-yyyy", CultureInfo.InvariantCulture)
                        };

                        if (!dict.TryGetValue(trxDt, out var list))
                        {
                            list = new List<InventoryReportModel>();
                            dict[trxDt] = list;
                        }
                        list.Add(model);
                    }
                }
            }
            catch
            {
                // swallow; summary report should still load even if this piece fails
            }
            return dict;
        }

        private static Dictionary<DateTime, List<InventoryReportModel>> GetTobaccoFrontOfficeVarianceByDate(
            string siteId,
            DateTime fromDate,
            DateTime toDate,
            int categoryId,
            int subCategoryId,
            string label)
        {
            var dict = new Dictionary<DateTime, List<InventoryReportModel>>();
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["SwiftIMSPark"]?.ConnectionString;
                if (string.IsNullOrWhiteSpace(cs)) return dict;

                using (var con = new SqlConnection(cs))
                using (var cmd = new SqlCommand("EXEC usp_GetTobaccoFrontReport @SiteId, @CategoryId, @SubCategoryId, @FromDate, @ToDate", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 480;
                    cmd.Parameters.AddWithValue("@SiteId", siteId ?? string.Empty);
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@SubCategoryId", subCategoryId);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@ToDate", toDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));

                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        con.Open();
                        da.Fill(dt);
                    }

                    foreach (DataRow r in dt.Rows)
                    {
                        if (!TryReadDate(r, "TransactionDate", out var trxDt)) continue;

                        // Front office tobacco report shows SubCategory as "Item" text in UI.
                        var itemName =
                            ReadCol(r, "SubCategory") ??
                            ReadCol(r, "Item") ??
                            ReadCol(r, "ItemCategoryName") ??
                            string.Empty;

                        var diff = ReadDecimalCol(r, "ItemDifferenceQuantityForDayBefore", fallbackCol: "DifferenceQuantity");

                        AddTo(dict, trxDt, new InventoryReportModel
                        {
                            ItemCategoryName = label ?? "Tobacco Front",
                            Item = itemName,
                            DifferenceQuantity = diff,
                            StrTransactionDate = trxDt.ToString("d-MMM-yyyy", CultureInfo.InvariantCulture)
                        });
                    }
                }
            }
            catch { }
            return dict;
        }

        private static Dictionary<DateTime, List<InventoryReportModel>> GetECigaretteFrontVarianceByDate(
            string siteId,
            DateTime fromDate,
            DateTime toDate,
            int categoryId)
        {
            var dict = new Dictionary<DateTime, List<InventoryReportModel>>();
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["SwiftIMSPark"]?.ConnectionString;
                if (string.IsNullOrWhiteSpace(cs)) return dict;

                using (var con = new SqlConnection(cs))
                using (var cmd = new SqlCommand("EXEC usp_GetE_CigrateFrontReport @SiteId, @CategoryId, @FromDate, @ToDate", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 480;
                    cmd.Parameters.AddWithValue("@SiteId", siteId ?? string.Empty);
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@ToDate", toDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));

                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        con.Open();
                        da.Fill(dt);
                    }

                    foreach (DataRow r in dt.Rows)
                    {
                        if (!TryReadDate(r, "TransactionDate", out var trxDt)) continue;

                        var itemName =
                            ReadCol(r, "Item") ??
                            ReadCol(r, "SubCategory") ??
                            ReadCol(r, "ItemCategoryName") ??
                            string.Empty;

                        var diff = ReadDecimalCol(r, "ItemDifferenceQuantityForDayBefore", fallbackCol: "DifferenceQuantity");

                        AddTo(dict, trxDt, new InventoryReportModel
                        {
                            ItemCategoryName = "E-Cigarette",
                            Item = itemName,
                            DifferenceQuantity = diff,
                            StrTransactionDate = trxDt.ToString("d-MMM-yyyy", CultureInfo.InvariantCulture)
                        });
                    }
                }
            }
            catch { }
            return dict;
        }

        private static Dictionary<DateTime, List<InventoryReportModel>> GetLottoFrontOfficeVarianceByDate(
            string siteId,
            DateTime fromDate,
            DateTime toDate)
        {
            var dict = new Dictionary<DateTime, List<InventoryReportModel>>();
            try
            {
                var provider = new LottoryProvider();
                var categoryId = (int)ItemCategoryEnum.Lotto;

                for (var dt = fromDate.Date; dt <= toDate.Date; dt = dt.AddDays(1))
                {
                    var record = provider.GetLottoPhysicalInventoryVoucher(dt, categoryId, siteId ?? string.Empty);
                    var items = record?.PhysicalInventoryVoucherItemList;
                    if (items == null || items.Count == 0) continue;

                    foreach (var it in items)
                    {
                        if (it == null) continue;
                        AddTo(dict, dt.Date, new InventoryReportModel
                        {
                            ItemCategoryName = "Lotto Front",
                            Item = it.Item ?? string.Empty,
                            DifferenceQuantity = it.ItemDifferenceQuantityForDayBefore,
                            StrTransactionDate = dt.ToString("d-MMM-yyyy", CultureInfo.InvariantCulture)
                        });
                    }
                }
            }
            catch { }
            return dict;
        }

        private static Dictionary<DateTime, List<InventoryReportModel>> MergeByDate(params Dictionary<DateTime, List<InventoryReportModel>>[] sources)
        {
            var result = new Dictionary<DateTime, List<InventoryReportModel>>();
            if (sources == null) return result;
            foreach (var src in sources)
            {
                if (src == null) continue;
                foreach (var kvp in src)
                {
                    if (!result.TryGetValue(kvp.Key.Date, out var list))
                    {
                        list = new List<InventoryReportModel>();
                        result[kvp.Key.Date] = list;
                    }
                    if (kvp.Value != null) list.AddRange(kvp.Value);
                }
            }
            return result;
        }

        private static void AddTo(Dictionary<DateTime, List<InventoryReportModel>> dict, DateTime dt, InventoryReportModel model)
        {
            dt = dt.Date;
            if (!dict.TryGetValue(dt, out var list))
            {
                list = new List<InventoryReportModel>();
                dict[dt] = list;
            }
            list.Add(model);
        }

        private static bool TryReadDate(DataRow r, string col, out DateTime dt)
        {
            dt = default;
            try
            {
                var v = r.Table.Columns.Contains(col) ? r[col] : null;
                if (v == null) return false;
                return DateTime.TryParse(Convert.ToString(v), out dt) && (dt = dt.Date) != default;
            }
            catch { return false; }
        }

        private static string ReadCol(DataRow r, string col)
        {
            try
            {
                if (r?.Table?.Columns == null) return null;
                if (!r.Table.Columns.Contains(col)) return null;
                return Convert.ToString(r[col]);
            }
            catch { return null; }
        }

        private static decimal ReadDecimalCol(DataRow r, string col, string fallbackCol = null)
        {
            decimal n;
            var s = ReadCol(r, col);
            if (!string.IsNullOrWhiteSpace(s) && decimal.TryParse(s, out n)) return n;
            if (!string.IsNullOrWhiteSpace(fallbackCol))
            {
                s = ReadCol(r, fallbackCol);
                if (!string.IsNullOrWhiteSpace(s) && decimal.TryParse(s, out n)) return n;
            }
            return 0;
        }

        private static Dictionary<DateTime, List<InventoryReportModel>> GetLottoBackOfficeVarianceByDate(
            string siteId,
            DateTime fromDate,
            DateTime toDate)
        {
            var dict = new Dictionary<DateTime, List<InventoryReportModel>>();
            try
            {
                var provider = new LottoryProvider();
                var categoryId = (int)ItemCategoryEnum.Lotto;

                for (var dt = fromDate.Date; dt <= toDate.Date; dt = dt.AddDays(1))
                {
                    var record = provider.GetLottoBackOffPhysicalInventoryVoucherLottoReport(dt, categoryId, siteId ?? string.Empty);
                    var items = record?.PhysicalInventoryVoucherItemList;
                    if (items == null || items.Count == 0) continue;

                    foreach (var it in items)
                    {
                        if (it == null) continue;
                        var model = new InventoryReportModel
                        {
                            ItemCategoryName = "Lotto Back",
                            Item = it.Item ?? string.Empty,
                            DifferenceQuantity = it.ItemDifferenceQuantityForDayBefore,
                            StrTransactionDate = dt.ToString("d-MMM-yyyy", CultureInfo.InvariantCulture)
                        };

                        if (!dict.TryGetValue(dt.Date, out var list))
                        {
                            list = new List<InventoryReportModel>();
                            dict[dt.Date] = list;
                        }
                        list.Add(model);
                    }
                }
            }
            catch
            {
                // swallow; summary report should still load even if this piece fails
            }
            return dict;
        }

        private static Dictionary<DateTime, (decimal Sold, decimal Payout)> GetLottoOnlineVarianceByDate(
            string siteId,
            DateTime fromDate,
            DateTime toDate)
        {
            var dict = new Dictionary<DateTime, (decimal Sold, decimal Payout)>();
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["SwiftIMSPark"]?.ConnectionString;
                if (string.IsNullOrWhiteSpace(cs)) return dict;

                using (var con = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
                    SELECT doc.SaleDocDate, dtl.ShiftDiffSold, dtl.ShiftDiffPayout
                    FROM Tbl_OnlineLottoSale dtl
                    INNER JOIN Tbl_SalesDocVoucher doc ON dtl.SalesDocID = doc.SalesDocID
                    WHERE doc.SiteId = @SiteId AND doc.ItemCategoryID = 2
                    AND doc.SaleDocDate >= @FromDate AND doc.SaleDocDate <= @ToDate", con))
                {
                    cmd.Parameters.AddWithValue("@SiteId", siteId ?? string.Empty);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Date.AddDays(1).AddSeconds(-1));

                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        con.Open();
                        da.Fill(dt);
                    }

                    foreach (DataRow r in dt.Rows)
                    {
                        if (!TryReadDate(r, "SaleDocDate", out var trxDt)) continue;
                        var sold = ReadDecimalCol(r, "ShiftDiffSold");
                        var payout = ReadDecimalCol(r, "ShiftDiffPayout");
                        dict[trxDt.Date] = (sold, payout);
                    }
                }
            }
            catch { }
            return dict;
        }

        private static Dictionary<DateTime, List<InventoryReportModel>> GroupInventoryByDate(IEnumerable<InventoryReportModel> items)
        {
            var dict = new Dictionary<DateTime, List<InventoryReportModel>>();
            if (items == null) return dict;

            foreach (var it in items)
            {
                if (it == null) continue;
                if (!TryParseReportDate(it.StrTransactionDate, out var dt)) continue;
                dt = dt.Date;
                if (!dict.TryGetValue(dt, out var list))
                {
                    list = new List<InventoryReportModel>();
                    dict[dt] = list;
                }
                list.Add(it);
            }
            return dict;
        }

        private static Dictionary<DateTime, TenderDetailParkModel> GroupSettlementByDate(IEnumerable<TenderDetailParkModel> items)
        {
            var dict = new Dictionary<DateTime, TenderDetailParkModel>();
            if (items == null) return dict;

            foreach (var it in items)
            {
                if (it == null) continue;
                if (!TryParseReportDate(it.StrSessionDate, out var dt)) continue;
                dt = dt.Date;
                if (!dict.ContainsKey(dt))
                    dict[dt] = it;
            }
            return dict;
        }

        private static InventoryReportModel PickMaxDiff(IEnumerable<InventoryReportModel> items)
        {
            if (items == null) return null;
            return items
                .Where(x => x != null)
                .OrderByDescending(x => Math.Abs(x.DifferenceQuantity))
                .FirstOrDefault();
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

        private static bool TryParseReportDate(string value, out DateTime dt)
        {
            dt = default;
            if (string.IsNullOrWhiteSpace(value)) return false;
            value = value.Trim();

            var formats = new[]
            {
                "dd-MMM-yyyy", "d-MMM-yyyy",
                "dd-M-yyyy", "d-M-yyyy",
                "yyyy-MM-dd",
                "MM/dd/yyyy", "M/d/yyyy"
            };

            return DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)
                   || DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)
                   || DateTime.TryParse(value, out dt);
        }

        private static string Serialize(object obj)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = 5000000 };
            var jsonData = serializer.Serialize(obj);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            List<SiteCompanyModel> result = report.GetSiteCompanyForDropdown();
            return Serialize(result);
        }

        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(int companyName)
        {
            List<SiteCommonModel> result = report.GetSiteByCompanyId(companyName);
            return Serialize(result);
        }
    }
}

