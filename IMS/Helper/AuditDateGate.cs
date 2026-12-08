using Data_Access;
using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Web;

namespace IMS.Helpers
{
    public static class AuditDateGate
    {
        private static readonly string[] DateFormats = { "dd-MMM-yyyy", "d-MMM-yyyy", "dd-MMMM-yyyy", "d-MMMM-yyyy", "yyyy-MM-dd" };
        public static readonly DateTime StatusFrom = new DateTime(2026, 1, 1);

        public static bool IsEnabled
        {
            get
            {
                string value = ConfigurationManager.AppSettings["SequentialAuditCheck"];
                if (string.IsNullOrWhiteSpace(value))
                    return true;
                value = value.Trim();
                if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase) || value == "0")
                    return false;
                if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) || value == "1")
                    return true;
                return true;
            }
        }

        public static DataTable GetDashboardAuditStatus(string siteId)
        {
            return GetAuditStatus(siteId, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(1));
        }

        public static DataTable GetPaperWorkAuditStatus(string siteId)
        {
            return GetAuditStatus(siteId, StatusFrom, DateTime.Today.AddDays(1));
        }

        public static DataTable Last30Days(DataTable status)
        {
            if (status == null)
                return new DataTable();
            DateTime cutoff = DateTime.Today.AddDays(-30);
            DataTable recent = status.Clone();
            foreach (DataRow row in status.Rows)
            {
                DateTime parsed;
                if (!status.Columns.Contains("TransactionDate") || !TryParseAuditDate(Convert.ToString(row["TransactionDate"]), out parsed) || parsed.Date >= cutoff)
                    recent.ImportRow(row);
            }
            return recent;
        }

        private static DataTable GetAuditStatus(string siteId, DateTime from, DateTime to)
        {
            if (string.IsNullOrWhiteSpace(siteId))
                return new DataTable();

            string sql = "EXEC [dbo].[usp_GetAuditPaperStatusList] '" + siteId.Replace("'", "''") + "','" + from.ToString("yyyy-MM-dd") + "','" + to.ToString("yyyy-MM-dd") + "'";
            DataTable status = Query.ShowResult.FetchDataTable(sql);
            return status ?? new DataTable();
        }

        public static bool TryGetEarliestPending(string siteId, out DateTime earliestPending)
        {
            earliestPending = DateTime.MinValue;
            if (!IsEnabled)
                return false;
            bool found = TryGetEarliestPending(GetPaperWorkAuditStatus(siteId), out earliestPending);
            Remember(siteId, found ? (DateTime?)earliestPending : null);
            return found;
        }

        public static void Remember(string siteId, DateTime? pending)
        {
            if (HttpContext.Current == null || HttpContext.Current.Session == null || string.IsNullOrWhiteSpace(siteId))
                return;
            HttpContext.Current.Session["EarliestPendingAudit"] = siteId + "|" + (pending.HasValue ? pending.Value.ToString("yyyy-MM-dd") : "");
        }

        public static bool TryReadRemembered(string siteId, out DateTime earliestPending, out bool known)
        {
            earliestPending = DateTime.MinValue;
            known = false;
            if (HttpContext.Current == null || HttpContext.Current.Session == null || string.IsNullOrWhiteSpace(siteId))
                return false;

            string raw = Convert.ToString(HttpContext.Current.Session["EarliestPendingAudit"]);
            int split = raw.IndexOf('|');
            if (split < 0 || !string.Equals(raw.Substring(0, split), siteId, StringComparison.OrdinalIgnoreCase))
                return false;

            known = true;
            string dateText = raw.Substring(split + 1);
            if (dateText.Length == 0)
                return false;
            return TryParseAuditDate(dateText, out earliestPending);
        }

        public static bool TryGetEarliestPending(DataTable status, out DateTime earliestPending)
        {
            earliestPending = DateTime.MinValue;
            if (status == null || !status.Columns.Contains("AuditStatus") || !status.Columns.Contains("TransactionDate"))
                return false;

            DateTime earliest = DateTime.MaxValue;
            bool found = false;
            foreach (DataRow row in status.Rows)
            {
                if (!string.Equals(Convert.ToString(row["AuditStatus"]), "Pending", StringComparison.OrdinalIgnoreCase))
                    continue;
                DateTime parsed;
                if (!TryParseAuditDate(Convert.ToString(row["TransactionDate"]), out parsed))
                    continue;
                if (parsed.Date < earliest)
                {
                    earliest = parsed.Date;
                    found = true;
                }
            }

            if (!found)
                return false;
            earliestPending = earliest;
            return true;
        }

        public static bool TryParseAuditDate(string text, out DateTime date)
        {
            date = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            text = text.Trim();
            if (DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("en-GB"), DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            return DateTime.TryParse(text, out date);
        }

        public static int ExtraDays
        {
            get
            {
                int days;
                if (!int.TryParse(ConfigurationManager.AppSettings["SequentialAuditExtraDays"], out days) || days < 0)
                    return 2;
                return days;
            }
        }

        public static DateTime AllowedThrough(DateTime blockDate)
        {
            return blockDate.Date.AddDays(ExtraDays);
        }

        public static string PendingMessage(DateTime pending)
        {
            DateTime allowed = AllowedThrough(pending);
            return "Paperwork for " + pending.ToString("dd-MMM-yyyy") + " is still pending. Audits are open through " + allowed.ToString("dd-MMM-yyyy") + ".";
        }
    }
}
