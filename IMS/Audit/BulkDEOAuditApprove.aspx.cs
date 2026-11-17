using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class BulkDEOAuditApprove : Page
    {
        private const string SessionDateFromKey = "BulkDEODateFrom";
        private const string SessionDateToKey = "BulkDEODateTo";
        private const string DefaultAssignee = "EMP00005";
        private static readonly string[] DateFormats = {
            "dd-MMM-yyyy", "d-MMM-yyyy", "dd-MMMM-yyyy", "d-MMMM-yyyy",
            "dd-MMM-yy", "d-MMM-yy", "dd MMM yyyy", "d MMM yyyy",
            "dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy",
            "dd/MMM/yyyy", "d/MMM/yyyy", "MM/dd/yyyy", "M/d/yyyy",
            "yyyy-MM-dd", "yyyy/MM/dd"
        };
        private static readonly string[] Sections = {
            "DEO Sales", "DEO Tender", "Other Sales", "Invoice", "Fuel Invoice",
            "Settlement", "Credit Invoice", "Return Invoice", "Other Invoice"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] == null)
            {
                Response.Redirect("../Default.aspx");
                return;
            }

            string roleId = Session["mRoleID"].ToString();
            if (roleId != "3" && roleId != "4")
            {
                Response.Redirect("../Common/Dashboard.aspx");
                return;
            }

            RegisterDatePicker();
            if (!IsPostBack)
            {
                if (Session[SessionDateFromKey] == null && Session["DEOAuditDateFrom"] != null)
                    Session[SessionDateFromKey] = Session["DEOAuditDateFrom"];
                if (Session[SessionDateToKey] == null && Session["DEOAuditDateTo"] != null)
                    Session[SessionDateToKey] = Session["DEOAuditDateTo"];
                RestoreFilterFromSession();
                BindPending();
            }
        }

        private void RegisterDatePicker()
        {
            string script = "if(window.jQuery&&jQuery.fn.datepicker){jQuery('#txtDateFrom,#txtToDate').datepicker({autoclose:true,format:'dd-M-yyyy',todayHighlight:true});}";
            ClientScript.RegisterStartupScript(GetType(), "bulkDeoDatePicker", script, true);
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            string fromText = txtDateFrom.Text.Trim();
            string toText = txtToDate.Text.Trim();
            DateTime fromDate;
            DateTime toDate;
            bool hasFrom = TryParseFilterDate(fromText, out fromDate);
            bool hasTo = TryParseFilterDate(toText, out toDate);

            if (fromText.Length > 0 && !hasFrom)
            {
                ShowMessage("Date From is not a valid date. Use dd-MMM-yyyy, for example 16-Oct-2026.", Color.DarkRed);
                return;
            }
            if (toText.Length > 0 && !hasTo)
            {
                ShowMessage("Date To is not a valid date. Use dd-MMM-yyyy, for example 16-Oct-2026.", Color.DarkRed);
                return;
            }
            if (hasFrom && hasTo && fromDate.Date > toDate.Date)
            {
                ShowMessage("Date From cannot be later than Date To.", Color.DarkRed);
                return;
            }

            if (hasFrom)
                fromText = fromDate.ToString("dd-MMM-yyyy");
            if (hasTo)
                toText = toDate.ToString("dd-MMM-yyyy");
            txtDateFrom.Text = fromText;
            txtToDate.Text = toText;
            Session[SessionDateFromKey] = fromText;
            Session[SessionDateToKey] = toText;
            BindPending();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtDateFrom.Text = "";
            txtToDate.Text = "";
            lblFilterMsg.Text = "";
            Session.Remove(SessionDateFromKey);
            Session.Remove(SessionDateToKey);
            BindPending();
        }

        protected void btnApproveSelected_Click(object sender, EventArgs e)
        {
            string roleId = Session["mRoleID"].ToString();
            string employeeId = EmployeeId();
            string remark = txtRemark.Text.Trim();
            if (remark.Length == 0)
                remark = "Bulk approved";
            if (remark.Length > 500)
                remark = remark.Substring(0, 500);

            int approved = 0;
            int forwarded = 0;
            int skipped = 0;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            FlowAccess access = LoadFlowAccess(Session["SId"] == null ? "" : Session["SId"].ToString());

            foreach (GridViewRow row in gvPending.Rows)
            {
                CheckBox chk = row.FindControl("chkSelect") as CheckBox;
                HiddenField hfId = row.FindControl("hfId") as HiddenField;
                HiddenField hfFlow = row.FindControl("hfFlow") as HiddenField;
                if (chk == null || !chk.Checked || hfId == null || hfFlow == null)
                    continue;

                AuditTarget target;
                if (!TryGetTarget(hfFlow.Value, out target))
                {
                    skipped++;
                    continue;
                }

                string key = target.FlowType + "|" + hfId.Value.Trim();
                if (!seen.Add(key))
                    continue;

                int result = ApproveOne(target, hfId.Value.Trim(), roleId, employeeId, remark, access);
                if (result == 1)
                    approved++;
                else if (result == 2)
                    forwarded++;
                else
                    skipped++;
            }

            if (approved == 0 && forwarded == 0 && skipped == 0)
            {
                ShowMessage("Select at least one DEO audit form.", Color.DarkRed);
                BindPending();
                return;
            }

            var parts = new List<string>();
            if (approved > 0)
                parts.Add(approved + " DEO audit form" + (approved == 1 ? "" : "s") + " approved");
            if (forwarded > 0)
                parts.Add(forwarded + " forwarded to the next approver");
            if (skipped > 0)
                parts.Add(skipped + " skipped because they are no longer waiting for your approval");
            ShowMessage(string.Join(". ", parts) + ".", approved > 0 || forwarded > 0 ? Color.DarkGreen : Color.DarkRed);
            BindPending();
        }

        private void BindPending()
        {
            try
            {
                DataTable pending = LoadPending();
                gvPending.DataSource = pending;
                gvPending.DataBind();
                SetFilterMessage(pending.Rows.Count);
            }
            catch (Exception ex)
            {
                gvPending.DataSource = CreatePendingTable();
                gvPending.DataBind();
                ShowMessage(ex.Message, Color.DarkRed);
            }
        }

        private DataTable LoadPending()
        {
            DataTable result = CreatePendingTable();
            if (Session["SId"] == null)
                return result;

            string employeeId = EmployeeId();
            if (employeeId.Length == 0)
                return result;

            DataSet ds = LoadDeoAudit(Session["SId"].ToString());
            if (ds == null || ds.Tables.Count == 0)
                return result;

            DateTime fromDate;
            DateTime toDate;
            DateTime? from = TryParseFilterDate(txtDateFrom.Text, out fromDate) ? fromDate : (DateTime?)null;
            DateTime? to = TryParseFilterDate(txtToDate.Text, out toDate) ? toDate : (DateTime?)null;
            Dictionary<string, string> latestForward = LoadLatestForward();
            FlowAccess access = LoadFlowAccess(Session["SId"].ToString());

            int tableCount = Math.Min(ds.Tables.Count, Sections.Length);
            for (int tableIndex = 0; tableIndex < tableCount; tableIndex++)
            {
                foreach (DataRow source in ds.Tables[tableIndex].Rows)
                {
                    string status = ColumnValue(source, "Status");
                    if (string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string url = ColumnValue(source, "Url", "URL");
                    AuditTarget target;
                    if (!TryGetTarget(FlowFromUrl(url), out target))
                        continue;

                    string idText = ColumnValue(source, "TransID");
                    if (idText.Length == 0)
                        continue;

                    DateTime rowDate;
                    string dateText = ColumnValue(source, "TransactionDocDate");
                    object rawDate = source.Table.Columns.Contains("TransactionDocDate") ? source["TransactionDocDate"] : null;
                    if (!TryGetRowDate(rawDate, out rowDate))
                    {
                        if (from.HasValue || to.HasValue)
                            continue;
                    }
                    else
                    {
                        if (from.HasValue && rowDate.Date < from.Value.Date)
                            continue;
                        if (to.HasValue && rowDate.Date > to.Value.Date)
                            continue;
                        dateText = rowDate.ToString("dd-MMM-yyyy");
                    }

                    if (!IsWaitingForEmployee(target, idText, employeeId, latestForward, access))
                        continue;

                    DataRow row = result.NewRow();
                    row["TransID"] = idText;
                    row["FlowType"] = target.FlowType;
                    row["TransactionDocDate"] = dateText;
                    row["SiteName"] = ColumnValue(source, "SiteName");
                    row["SiteId"] = ColumnValue(source, "Siteid", "SiteId");
                    row["Section"] = Sections[tableIndex];
                    row["FormName"] = target.FormName;
                    row["Detail"] = DetailText(source);
                    row["Status"] = status;
                    row["Url"] = url;
                    result.Rows.Add(row);
                }
            }

            return result;
        }

        private static DataSet LoadDeoAudit(string siteId)
        {
            DataSet ds = new DataSet();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand("EXEC [dbo].[usp_GetAuditStatusForDEO_v1] @SiteCode", connection))
            {
                command.CommandTimeout = 120;
                command.Parameters.Add("@SiteCode", SqlDbType.VarChar, 50).Value = siteId;
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    adapter.Fill(ds);
            }
            return ds;
        }

        private Dictionary<string, string> LoadLatestForward()
        {
            var latest = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string sql = @"
SELECT c.TransactionID, c.TransactionType, c.ForwardedTo
FROM Tbl_Conversation c
INNER JOIN (
    SELECT TransactionID, TransactionType, MAX(ConversationID) AS MaxId
    FROM Tbl_Conversation
    WHERE TransactionType IN ('AECS','AFS','ATS','AMS','ALS','ASS','AUS','ADS','ATD','AOS','PCS','AI','FISE','ASA','ARI','ACI','ACW')
    GROUP BY TransactionID, TransactionType
) latest ON c.ConversationID = latest.MaxId";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string flow = Convert.ToString(reader["TransactionType"]).Trim().ToUpperInvariant();
                    string id = Convert.ToString(reader["TransactionID"]).Trim();
                    latest[flow + "|" + NormalizeId(id)] = Convert.ToString(reader["ForwardedTo"]).Trim();
                }
            }
            return latest;
        }

        private FlowAccess LoadFlowAccess(string siteId)
        {
            var access = new FlowAccess();
            string sql = @"
SELECT ForwardedTo
FROM Tbl_ApprovalFlow
WHERE Approver=1
  AND ISNULL(Active,1)=1
  AND (SiteId=@site OR SiteId='0' OR SiteId IS NULL OR LTRIM(RTRIM(SiteId))='')
ORDER BY CASE WHEN SiteId=@site THEN 0 ELSE 1 END, ApprovalFlowID";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@site", SqlDbType.VarChar, 50).Value = siteId ?? "";
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string forwardedTo = Convert.ToString(reader["ForwardedTo"]).Trim();
                        if (forwardedTo.Length == 0 || access.FinalApprovers.Contains(forwardedTo))
                            continue;
                        access.OrderedApprovers.Add(forwardedTo);
                        access.FinalApprovers.Add(forwardedTo);
                    }
                }
            }

            if (access.FinalApprovers.Count == 0)
            {
                access.FinalApprovers.Add(DefaultAssignee);
                access.OrderedApprovers.Add(DefaultAssignee);
            }
            return access;
        }

        private static bool IsWaitingForEmployee(AuditTarget target, string idText, string employeeId, Dictionary<string, string> latestForward, FlowAccess access)
        {
            int conversationId;
            if (!TryConversationId(idText, out conversationId))
                return false;

            string key = target.ConversationType + "|" + conversationId.ToString(CultureInfo.InvariantCulture);
            string forwardedTo;
            if (!latestForward.TryGetValue(key, out forwardedTo) || forwardedTo.Length == 0)
                return access.FinalApprovers.Contains(employeeId);

            return string.Equals(forwardedTo, employeeId, StringComparison.OrdinalIgnoreCase);
        }

        private int ApproveOne(AuditTarget target, string idText, string roleId, string employeeId, string remark, FlowAccess access)
        {
            int conversationId;
            if (!TryConversationId(idText, out conversationId))
                return 0;
            if (IsAlreadyApproved(target, idText))
                return 0;

            bool finalApproval = access.FinalApprovers.Contains(employeeId);
            string forwardTo = employeeId;
            if (!finalApproval)
            {
                forwardTo = access.NextFinalApprover(employeeId);
                if (forwardTo.Length == 0)
                    return 0;
            }

            string commentColumn = roleId == "4" ? target.App2Comment : target.App1Comment;
            string dateColumn = roleId == "4" ? "App2Date" : "App1Date";
            var sets = new StringBuilder();
            sets.Append(target.ReturnColumn).Append("=0");
            if (!string.IsNullOrEmpty(commentColumn))
                sets.Append(", ").Append(commentColumn).Append("=@comment");
            if (finalApproval)
            {
                sets.Append(", ").Append(target.StatusColumn).Append("=3");
                if (target.AlsoSetStatus)
                    sets.Append(", Status=3");
                sets.Append(", IsApproved=1");
                if (target.SetAppDate)
                    sets.Append(", ").Append(dateColumn).Append("=@today");
                sets.Append(", ApprovedDate=@today");
            }
            else
            {
                sets.Append(", ").Append(target.StatusColumn).Append("=2");
            }

            string sql = "UPDATE " + target.TableName + " SET " + sets
                + " WHERE " + target.IdColumn + "=@id AND ISNULL(IsApproved,0)=0";

            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    string holder = CurrentHolder(connection, transaction, target, conversationId);
                    bool heldByEmployee = string.Equals(holder, employeeId, StringComparison.OrdinalIgnoreCase);
                    bool unassigned = holder.Length == 0;
                    if (!heldByEmployee && !(unassigned && finalApproval))
                    {
                        transaction.Rollback();
                        return 0;
                    }

                    int updated;
                    using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                    {
                        if (!string.IsNullOrEmpty(commentColumn))
                            command.Parameters.Add("@comment", SqlDbType.VarChar, 500).Value = remark;
                        if (finalApproval)
                            command.Parameters.Add("@today", SqlDbType.Date).Value = DateTime.Today;
                        AddIdParameter(command, target, idText);
                        updated = command.ExecuteNonQuery();
                    }

                    bool saved = target.AllowMultipleRows ? updated >= 1 : updated == 1;
                    if (!saved)
                    {
                        transaction.Rollback();
                        return 0;
                    }

                    using (SqlCommand command = new SqlCommand("EXEC [dbo].[usp_InsertConversation] @id, @forwardedBy, @forwardedTo, @remarks, @transactionType", connection, transaction))
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = conversationId;
                        command.Parameters.Add("@forwardedBy", SqlDbType.VarChar, 50).Value = employeeId;
                        command.Parameters.Add("@forwardedTo", SqlDbType.VarChar, 50).Value = forwardTo;
                        command.Parameters.Add("@remarks", SqlDbType.NVarChar, 500).Value = remark;
                        command.Parameters.Add("@transactionType", SqlDbType.VarChar, 10).Value = target.ConversationType;
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return finalApproval ? 1 : 2;
                }
                catch
                {
                    transaction.Rollback();
                    return 0;
                }
            }
        }

        private static string CurrentHolder(SqlConnection connection, SqlTransaction transaction, AuditTarget target, int conversationId)
        {
            using (SqlCommand command = new SqlCommand(@"
SELECT TOP 1 ForwardedTo
FROM Tbl_Conversation
WHERE TransactionID=@id AND TransactionType=@flow
ORDER BY ConversationID DESC", connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = conversationId;
                command.Parameters.Add("@flow", SqlDbType.VarChar, 10).Value = target.ConversationType;
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? "" : Convert.ToString(value).Trim();
            }
        }

        private bool IsAlreadyApproved(AuditTarget target, string idText)
        {
            string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM " + target.TableName
                + " WHERE " + target.IdColumn + "=@id AND ISNULL(IsApproved,0)=0) THEN 0 ELSE 1 END";
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddIdParameter(command, target, idText);
                object value = command.ExecuteScalar();
                if (value == null || value == DBNull.Value)
                    return true;
                return Convert.ToInt32(value) == 1;
            }
        }

        private static void AddIdParameter(SqlCommand command, AuditTarget target, string idText)
        {
            if (target.IdIsText)
                command.Parameters.Add("@id", SqlDbType.VarChar, 50).Value = idText;
            else
            {
                decimal id;
                if (!decimal.TryParse(idText, NumberStyles.Any, CultureInfo.InvariantCulture, out id)
                    && !decimal.TryParse(idText, out id))
                    id = 0;
                command.Parameters.Add("@id", SqlDbType.Decimal).Value = id;
            }
        }

        private static bool TryGetTarget(string flowType, out AuditTarget target)
        {
            switch ((flowType ?? "").Trim().ToUpperInvariant())
            {
                case "AECS":
                    target = Sales("AECS", "e-Cigarette Sale");
                    return true;
                case "AFS":
                    target = Sales("AFS", "Fuel Sale");
                    return true;
                case "AMS":
                    target = Sales("AMS", "Milk Sale");
                    return true;
                case "ALS":
                    target = Sales("ALS", "Lotto Sale");
                    return true;
                case "AOS":
                    target = Sales("AOS", "Other Sale");
                    return true;
                case "ATS":
                    target = new AuditTarget("ATS", "ATS", "Tobacco Sale", "DEOSaleDocVoucher", "SaleDocID", false, "IsReturned", "Status", false, "App1Comment", "App2Comment", true, false);
                    return true;
                case "ASS":
                    target = Simple("ASS", "ASS", "Skip Sale", "tbl_SkipSale", "SkipID", "IsReturned");
                    return true;
                case "AUS":
                    target = Simple("AUS", "AUS", "Uber Sale", "tbl_UberSale", "UberID", "IsReturned");
                    return true;
                case "ADS":
                    target = Simple("ADS", "ADS", "Doordash Sale", "tbl_DoordashSale", "ID", "IsReturned");
                    return true;
                case "ATD":
                    target = new AuditTarget("ATD", "ATD", "Tender", "TenderDetail", "TenderID", false, "IsReturned", "Status", false, "App1Comments", "App2Comments", false, false);
                    return true;
                case "ACW":
                    target = Simple("ACW", "ACW", "Car Wash", "tbl_CarWash", "ID", "IsReturn");
                    return true;
                case "PCS":
                    target = new AuditTarget("PCS", "PCS", "Phone Card", "Tbl_PhoneCardSaleVoucher", "PhoneCardSaleVoucherID", false, "IsReturn", "Status", false, "App1Comment", "App2Comment", false, false);
                    return true;
                case "AI":
                    target = new AuditTarget("AI", "AI", "Invoice", "tbl_invoice", "InvoiceID", false, "IsReturn", "AuditStatus", true, "App1Comment", "App2Comment", true, false);
                    return true;
                case "OINV":
                    target = new AuditTarget("OINV", "AI", "Other Invoice", "tbl_OtherInvoice", "InvoiceID", false, "IsReturn", "AuditStatus", true, "App1Comment", "App2Comment", true, false);
                    return true;
                case "FISE":
                    target = new AuditTarget("FISE", "FISE", "Fuel Invoice", "tbl_FuelInvoiceEntry", "FuelEntryNo", true, "IsReturn", "Status", false, "App1Comment", "App2Comment", true, true);
                    return true;
                case "ASA":
                    target = Simple("ASA", "ASA", "Settlement", "Tbl_SettlementVoucher", "SettlementVoucherID", "IsReturned");
                    return true;
                case "ARI":
                    target = new AuditTarget("ARI", "ARI", "Credit Invoice", "Tbl_InvoiceShortageSettlement", "ShortageSettlementID", false, "IsReturn", "AuditStatus", false, "App1Comment", "App2Comment", true, false);
                    return true;
                case "ACI":
                    target = new AuditTarget("ACI", "ACI", "Return Invoice", "Tbl_ReturnInventory", "ReturnInventoryID", false, "IsReturn", "AuditStatus", false, "App1Comment", "App2Comment", true, false);
                    return true;
                default:
                    target = null;
                    return false;
            }
        }

        private static AuditTarget Sales(string flow, string formName)
        {
            return new AuditTarget(flow, flow, formName, "Tbl_SalesDocVoucher", "SalesDocID", false, "IsReturned", "Status", false, "App1Comment", "App2Comment", true, false);
        }

        private static AuditTarget Simple(string flow, string conversation, string formName, string table, string idColumn, string returnColumn)
        {
            return new AuditTarget(flow, conversation, formName, table, idColumn, false, returnColumn, "Status", false, null, null, false, false);
        }

        private static string FlowFromUrl(string url)
        {
            string value = (url ?? "").ToLowerInvariant();
            if (value.Contains("auditfuelinvoiceentry"))
                return "FISE";
            if (value.Contains("auditinvoicenew") || value.Contains("auditinvoice.aspx"))
                return "AI";
            if (value.Contains("auditotherinvoice"))
                return "OINV";
            if (value.Contains("auditphonecardsale"))
                return "PCS";
            if (value.Contains("auditecigarettesale") || value.Contains("auditeCigarettesale"))
                return "AECS";
            if (value.Contains("audittobacco"))
                return "ATS";
            if (value.Contains("auditmilk"))
                return "AMS";
            if (value.Contains("auditlotto.aspx"))
                return "ALS";
            if (value.Contains("auditskipsale"))
                return "ASS";
            if (value.Contains("uber"))
                return "AUS";
            if (value.Contains("doordash"))
                return "ADS";
            if (value.Contains("auditcarwash"))
                return "ACW";
            if (value.Contains("audittendernew") || value.Contains("audittenderdetails"))
                return "ATD";
            if (value.Contains("auditother.aspx"))
                return "AOS";
            if (value.Contains("auditsettlement"))
                return "ASA";
            if (value.Contains("auditclaimsettle"))
                return "ARI";
            if (value.Contains("auditreturninventory"))
                return "ACI";
            if (value.Contains("auditfuel.aspx"))
                return "AFS";
            return null;
        }

        private static string DetailText(DataRow source)
        {
            string detail = ColumnValue(source, "ItemCategoryName", "VendorName", "ItemDescript");
            string invoiceNo = ColumnValue(source, "InvoiceNo", "SaleDocNo");
            if (invoiceNo.Length > 0)
                detail = detail.Length == 0 ? invoiceNo : detail + " / " + invoiceNo;
            return detail;
        }

        private static DataTable CreatePendingTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("TransID");
            table.Columns.Add("FlowType");
            table.Columns.Add("TransactionDocDate");
            table.Columns.Add("SiteName");
            table.Columns.Add("SiteId");
            table.Columns.Add("Section");
            table.Columns.Add("FormName");
            table.Columns.Add("Detail");
            table.Columns.Add("Status");
            table.Columns.Add("Url");
            return table;
        }

        private void SetFilterMessage(int count)
        {
            DateTime fromDate;
            DateTime toDate;
            bool hasFrom = TryParseFilterDate(txtDateFrom.Text, out fromDate);
            bool hasTo = TryParseFilterDate(txtToDate.Text, out toDate);
            string waiting = count + " DEO audit form" + (count == 1 ? "" : "s") + " waiting for your approval";
            if (!hasFrom && !hasTo)
            {
                ShowMessage(waiting + ".", count == 0 ? Color.DarkRed : Color.DarkGreen);
                return;
            }

            string range = (hasFrom ? fromDate.ToString("dd-MMM-yyyy") : "start")
                + " to "
                + (hasTo ? toDate.ToString("dd-MMM-yyyy") : "end");
            ShowMessage(waiting + " for " + range + ".", count == 0 ? Color.DarkRed : Color.DarkGreen);
        }

        private void ShowMessage(string message, Color color)
        {
            lblFilterMsg.ForeColor = color;
            lblFilterMsg.Text = message;
        }

        private void RestoreFilterFromSession()
        {
            if (Session[SessionDateFromKey] != null)
                txtDateFrom.Text = Session[SessionDateFromKey].ToString();
            if (Session[SessionDateToKey] != null)
                txtToDate.Text = Session[SessionDateToKey].ToString();
        }

        private string EmployeeId()
        {
            object value = Session["EId"] ?? Session["EID"];
            return value == null ? "" : value.ToString().Trim();
        }

        private static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            connection.Open();
            return connection;
        }

        private static string ColumnValue(DataRow row, params string[] names)
        {
            foreach (string name in names)
            {
                if (row.Table.Columns.Contains(name) && row[name] != DBNull.Value)
                    return Convert.ToString(row[name]).Trim();
            }
            return "";
        }

        private static string NormalizeId(string id)
        {
            decimal number;
            if (decimal.TryParse(id, NumberStyles.Any, CultureInfo.InvariantCulture, out number)
                || decimal.TryParse(id, out number))
                return decimal.Truncate(number).ToString("0", CultureInfo.InvariantCulture);
            return (id ?? "").Trim();
        }

        private static bool TryConversationId(string idText, out int conversationId)
        {
            conversationId = 0;
            decimal number;
            if (!decimal.TryParse(idText, NumberStyles.Any, CultureInfo.InvariantCulture, out number)
                && !decimal.TryParse(idText, out number))
                return false;
            if (number != decimal.Truncate(number) || number <= 0 || number > int.MaxValue)
                return false;
            conversationId = (int)number;
            return true;
        }

        private static bool TryGetRowDate(object value, out DateTime date)
        {
            date = DateTime.MinValue;
            if (value == null || value == DBNull.Value)
                return false;
            if (value is DateTime)
            {
                date = (DateTime)value;
                return true;
            }
            return TryParseFilterDate(Convert.ToString(value), out date);
        }

        private static bool TryParseFilterDate(string text, out DateTime date)
        {
            date = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            text = text.Trim().TrimStart('-');
            if (DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("en-GB"), DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date);
        }

        private sealed class AuditTarget
        {
            public AuditTarget(string flowType, string conversationType, string formName, string tableName, string idColumn, bool idIsText, string returnColumn, string statusColumn, bool alsoSetStatus, string app1Comment, string app2Comment, bool setAppDate, bool allowMultipleRows)
            {
                FlowType = flowType;
                ConversationType = conversationType;
                FormName = formName;
                TableName = tableName;
                IdColumn = idColumn;
                IdIsText = idIsText;
                ReturnColumn = returnColumn;
                StatusColumn = statusColumn;
                AlsoSetStatus = alsoSetStatus;
                App1Comment = app1Comment;
                App2Comment = app2Comment;
                SetAppDate = setAppDate;
                AllowMultipleRows = allowMultipleRows;
            }

            public string FlowType { get; private set; }
            public string ConversationType { get; private set; }
            public string FormName { get; private set; }
            public string TableName { get; private set; }
            public string IdColumn { get; private set; }
            public bool IdIsText { get; private set; }
            public string ReturnColumn { get; private set; }
            public string StatusColumn { get; private set; }
            public bool AlsoSetStatus { get; private set; }
            public string App1Comment { get; private set; }
            public string App2Comment { get; private set; }
            public bool SetAppDate { get; private set; }
            public bool AllowMultipleRows { get; private set; }
        }

        private sealed class FlowAccess
        {
            public FlowAccess()
            {
                OrderedApprovers = new List<string>();
                FinalApprovers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }

            public List<string> OrderedApprovers { get; private set; }
            public HashSet<string> FinalApprovers { get; private set; }

            public string NextFinalApprover(string employeeId)
            {
                foreach (string approver in OrderedApprovers)
                {
                    if (!string.Equals(approver, employeeId, StringComparison.OrdinalIgnoreCase))
                        return approver;
                }
                return "";
            }
        }
    }
}
